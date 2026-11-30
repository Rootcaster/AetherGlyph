using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AetherGlyph;

/// <summary>La copie d'une fiche de joueur que le MJ garde et met à jour depuis le chat.</summary>
[Serializable]
public class PlayerSheet
{
    /// <summary>Nom du personnage FF14 du joueur : sert à reconnaître ses messages dans le chat.</summary>
    public string Owner = "";
    public Character Sheet = new();
    public string LastLine = "";
    public DateTime LastUpdate;
    public DateTime Imported;
}

/// <summary>Code de fiche à coller en message privé Discord, et balise d'état lue dans le chat du jeu.</summary>
public static partial class ShareCode
{
    private const string Prefix = "AEG1:";
    /// <summary>Préfixe d'avant le changement de nom du jeu : encore accepté à l'import, même format.</summary>
    private const string LegacyPrefix = "GVC1:";
    private const int MaxDecodedBytes = 200_000;

    private static readonly JsonSerializerOptions Json = new()
    {
        IncludeFields = true,
        IgnoreReadOnlyProperties = true,
    };

    private sealed class Envelope
    {
        public string Owner = "";
        public Character? Sheet = null;
    }

    /// <summary>Encode la fiche (sans les notes personnelles) en un code texte compact.</summary>
    public static string Export(Character c, string owner)
    {
        var copy = JsonSerializer.Deserialize<Character>(JsonSerializer.Serialize(c, Json), Json)!;
        copy.Notes = "";
        var json = JsonSerializer.SerializeToUtf8Bytes(new Envelope { Owner = owner, Sheet = copy }, Json);
        using var buffer = new MemoryStream();
        using (var deflate = new DeflateStream(buffer, CompressionLevel.SmallestSize, true))
            deflate.Write(json);
        return Prefix + Convert.ToBase64String(buffer.ToArray());
    }

    /// <summary>Décode un code de fiche. Le contenu vient d'un autre joueur : tout est borné et vérifié.</summary>
    public static bool TryDecode(string code, out PlayerSheet player, out string error)
    {
        player = new PlayerSheet();
        error = "";
        code = (code ?? "").Trim().Trim('`').Trim();
        var at = code.IndexOf(Prefix, StringComparison.Ordinal);
        if (at < 0) at = code.IndexOf(LegacyPrefix, StringComparison.Ordinal);
        if (at < 0)
        {
            error = "Le presse-papiers ne contient pas de code de fiche (il commence par AEG1:).";
            return false;
        }

        try
        {
            var raw = Convert.FromBase64String(code[(at + Prefix.Length)..].Trim());
            using var input = new DeflateStream(new MemoryStream(raw), CompressionMode.Decompress);
            using var output = new MemoryStream();
            var chunk = new byte[8192];
            int read;
            while ((read = input.Read(chunk, 0, chunk.Length)) > 0)
            {
                output.Write(chunk, 0, read);
                if (output.Length > MaxDecodedBytes) throw new InvalidDataException("trop gros");
            }

            var env = JsonSerializer.Deserialize<Envelope>(output.ToArray(), Json);
            if (env?.Sheet == null) throw new InvalidDataException("vide");
            var c = env.Sheet;
            Sanitize(c);
            player.Owner = Cut(env.Owner, 40).Trim();
            player.Sheet = c;
            player.Imported = DateTime.Now;
            if (player.Owner.Length == 0)
            {
                error = "Ce code n'indique pas le nom du joueur en jeu : il doit être créé en étant connecté à son personnage.";
                return false;
            }

            return true;
        }
        catch (Exception)
        {
            error = "Code de fiche illisible : il est incomplet ou abîmé. Demande au joueur de le recopier en entier.";
            return false;
        }
    }

    private static string Cut(string? s, int max)
    {
        s ??= "";
        return s.Length <= max ? s : s[..max];
    }

    private static void Sanitize(Character c)
    {
        c.Name = Cut(c.Name, 60);
        c.Descriptor = Cut(c.Descriptor, 60);
        c.Type = Cut(c.Type, 60);
        c.Concept = Cut(c.Concept, 200);
        c.Peuple = Cut(c.Peuple, 60);
        c.Poste = Cut(c.Poste, 60);
        c.VocationOrigin = Cut(c.VocationOrigin, 100);
        c.Weapon = Cut(c.Weapon, 100);
        c.Weakness = Cut(c.Weakness, 100);
        c.TypeAbilities = Cut(c.TypeAbilities, 1000);
        c.PosteAbilities = Cut(c.PosteAbilities, 1000);
        c.TraitCatalog = Cut(c.TraitCatalog, 60);
        c.TraitName = Cut(c.TraitName, 100);
        c.TraitDesc = Cut(c.TraitDesc, 500);
        c.PowerCatalog = Cut(c.PowerCatalog, 60);
        c.PowerName = Cut(c.PowerName, 100);
        c.PowerDesc = Cut(c.PowerDesc, 500);
        c.Eclat1 = Cut(c.Eclat1, 100);
        c.Eclat2 = Cut(c.Eclat2, 100);
        c.Notes = "";
        c.Cur ??= [0, 0, 0];
        c.Max ??= [0, 0, 0];
        c.Edge ??= [0, 0, 0];
        c.Recoveries ??= new bool[4];
        c.Progress ??= new bool[4];
        c.Skills ??= [];
        c.Modifiers ??= [];
        if (c.Skills.Count > 30) c.Skills.RemoveRange(30, c.Skills.Count - 30);
        if (c.Modifiers.Count > 30) c.Modifiers.RemoveRange(30, c.Modifiers.Count - 30);
        c.Skills.RemoveAll(s => s == null);
        c.Modifiers.RemoveAll(m => m == null);
        foreach (var s in c.Skills)
        {
            s.Name = Cut(s.Name, 60);
            s.Level = Math.Clamp(s.Level, 1, 2);
        }

        foreach (var m in c.Modifiers) m.Name = Cut(m.Name, 60);
        c.Xp = Math.Clamp(c.Xp, 0, 999);
        c.WeaponDamage = Math.Clamp(c.WeaponDamage, 0, 20);
        c.Armor = Math.Clamp(c.Armor, 0, 9);
        c.Clamp();
    }

    /// <summary>Ajoute ou remplace la fiche du joueur dans la table du MJ (une fiche par joueur).</summary>
    public static string Store(List<PlayerSheet> party, PlayerSheet player)
    {
        var i = party.FindIndex(x => x.Owner.Equals(player.Owner, StringComparison.OrdinalIgnoreCase));
        if (i >= 0)
        {
            party[i] = player;
            return $"Fiche de {player.Owner} remplacée : {player.Sheet.Name}.";
        }

        party.Add(player);
        return $"Fiche de {player.Owner} ajoutée : {player.Sheet.Name}.";
    }

    // ---------------------------------------------------------------- balise d'état dans le chat

    /// <summary>« [P 9/12 · C 13/13 · É 15/19] » : les Réserves, ajoutées aux résultats pour le MJ.</summary>
    public static string StateTag(Character c, bool labelled = false) =>
        $"[{(labelled ? "État : " : "")}P {c.Cur[0]}/{c.Max[0]} · C {c.Cur[1]}/{c.Max[1]} · É {c.Cur[2]}/{c.Max[2]}]";

    [GeneratedRegex(@"\[(?:État : )?P (\d{1,2})/(\d{1,2}) · C (\d{1,2})/(\d{1,2}) · É (\d{1,2})/(\d{1,2})\]")]
    private static partial Regex StateRegex();

    /// <summary>Si le message porte une balise d'état, met à jour la fiche du joueur qui l'a écrit.</summary>
    public static bool ApplyChat(List<PlayerSheet> party, string sender, string text)
    {
        if (party.Count == 0 || sender.Length == 0) return false;
        var m = StateRegex().Match(text);
        if (!m.Success) return false;
        var player = party.Find(x => x.Owner.Length > 0 && sender.Contains(x.Owner, StringComparison.OrdinalIgnoreCase));
        if (player == null) return false;
        var c = player.Sheet;
        for (var i = 0; i < 3; i++)
        {
            c.Max[i] = Math.Clamp(int.Parse(m.Groups[2 + (i * 2)].Value), 0, 99);
            c.Cur[i] = Math.Clamp(int.Parse(m.Groups[1 + (i * 2)].Value), 0, c.Max[i]);
        }

        var line = text.Remove(m.Index, m.Length).Trim();
        player.LastLine = Cut(line.Length > 0 ? line : "État annoncé", 300);
        player.LastUpdate = DateTime.Now;
        return true;
    }
}
