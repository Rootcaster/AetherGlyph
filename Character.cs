using System;
using System.Collections.Generic;
using System.Text;

namespace AetherGlyph;

[Serializable]
public class Skill
{
    public string Name = "";
    /// <summary>1 = entraîné (−1 cran), 2 = spécialisé (−2 crans).</summary>
    public int Level = 1;
}

/// <summary>Une facilité cochable au moment du jet : maîtrise, outil, aptitude, trait.</summary>
[Serializable]
public class Modifier
{
    public string Name = "";
    /// <summary>0 = entraînement (compte comme la compétence du jet), 1 = atout (2 max par jet), 2 = aptitude ou autre.</summary>
    public int Kind = 2;
    /// <summary>0 = tous les jets, 1 = Action, 2 = Attaque, 3 = Défense.</summary>
    public int Mode;
    /// <summary>Crans de Difficulté retirés.</summary>
    public int Steps = 1;
    /// <summary>Dégâts ajoutés à une attaque réussie.</summary>
    public int Damage;
    /// <summary>Points à payer dans la Réserve du jet.</summary>
    public int Cost;

    public bool AppliesTo(int rollMode) => this.Mode == 0 || this.Mode - 1 == rollMode;

    public string Summary()
    {
        var parts = new List<string>();
        if (this.Steps > 0) parts.Add(this.Steps == 1 ? "−1 cran" : $"−{this.Steps} crans");
        if (this.Damage > 0) parts.Add(this.Damage == 1 ? "+1 dégât" : $"+{this.Damage} dégâts");
        if (this.Cost > 0) parts.Add(this.Cost == 1 ? "1 point" : $"{this.Cost} points");
        return string.Join(", ", parts);
    }
}

[Serializable]
public class Character
{
    public string Name = "Nouveau personnage";
    public string Descriptor = "";
    public string Type = "Bretteur";
    public string Concept = "";
    public string Peuple = "";
    public int Rank = 1;
    public int Xp;
    /// <summary>Manière de se battre de la Vocation (ancien « poste »).</summary>
    public string Poste = "En première ligne";
    /// <summary>Phrase d'origine de la Vocation dans le livre, ou « Sur mesure ».</summary>
    public string VocationOrigin = "";

    // Index : 0 Puissance, 1 Célérité, 2 Éther
    public int[] Cur = [11, 10, 7];
    public int[] Max = [11, 10, 7];
    public int[] Edge = [1, 0, 0];
    public int Effort = 1;

    public string Weapon = "";
    public int WeaponDamage = 4;
    public int Armor = 1;
    /// <summary>Tenue plus lourde que ce que le Type permet : Effort de Célérité +1 par niveau.</summary>
    public bool OverArmored;
    /// <summary>Bouclier tenu en main : défenses de Puissance et de Célérité facilitées d'un cran, pas contre les sorts.</summary>
    public bool Shield;

    public List<Skill> Skills = [];
    public List<Modifier> Modifiers = [];
    public string Weakness = "";
    public string TypeAbilities = "";
    public string PosteAbilities = "";

    public string TraitCatalog = "";
    public string TraitName = "";
    public string TraitDesc = "";
    public string PowerCatalog = "";
    public string PowerName = "";
    public string PowerDesc = "";
    public bool PowerUsed;

    public string Eclat1 = "";
    public string Eclat2 = "";
    public bool[] Recoveries = new bool[4];
    public bool[] Progress = new bool[4];
    public string Notes = "";

    /// <summary>Nombre de Réserves à 0 : 0 En forme, 1 Affaibli, 2 À terre, 3 Hors-jeu.</summary>
    public int EmptyPools()
    {
        var n = 0;
        for (var i = 0; i < 3; i++)
            if (this.Cur[i] <= 0) n++;
        return n;
    }

    public bool Weakened => this.EmptyPools() >= 1;

    public string StateLabel => this.EmptyPools() switch
    {
        0 => "En forme",
        1 => "Affaibli",
        2 => "À terre",
        _ => "Hors-jeu",
    };

    /// <summary>Retire des dégâts (Armure déjà déduite) : Puissance, puis Célérité, puis Éther.</summary>
    public void TakeDamage(int dmg)
    {
        for (var i = 0; i < 3 && dmg > 0; i++)
        {
            var take = Math.Min(this.Cur[i], dmg);
            this.Cur[i] -= take;
            dmg -= take;
        }
    }

    /// <summary>Retire les compétences et facilités strictement identiques, laissées par un ancien bug d'enregistrement. Renvoie vrai si la fiche a changé.</summary>
    public bool RemoveDuplicates()
    {
        this.Skills ??= [];
        this.Modifiers ??= [];
        var before = this.Skills.Count + this.Modifiers.Count;
        var seen = new HashSet<string>();
        this.Skills.RemoveAll(s => s == null || !seen.Add($"{s.Name}|{s.Level}"));
        seen.Clear();
        this.Modifiers.RemoveAll(m => m == null || !seen.Add($"{m.Name}|{m.Kind}|{m.Mode}|{m.Steps}|{m.Damage}|{m.Cost}|{m.AppliesTo}"));
        return this.Skills.Count + this.Modifiers.Count != before;
    }

    public void Clamp()
    {
        this.Rank = Math.Clamp(this.Rank, 1, 6);
        this.Effort = Math.Clamp(this.Effort, 1, 6);
        this.Modifiers ??= [];
        this.VocationOrigin ??= "";
        // Fiches d'avant l'édition des Vocations : le poste devient une manière de se battre.
        this.Poste = Vocations.Migrate(this.Poste);
        foreach (var m in this.Modifiers)
        {
            m.Kind = Math.Clamp(m.Kind, 0, 2);
            m.Mode = Math.Clamp(m.Mode, 0, 3);
            m.Steps = Math.Clamp(m.Steps, 0, 3);
            m.Damage = Math.Clamp(m.Damage, 0, 20);
            m.Cost = Math.Clamp(m.Cost, 0, 20);
        }

        if (this.Cur.Length != 3) this.Cur = [0, 0, 0];
        if (this.Max.Length != 3) this.Max = [0, 0, 0];
        if (this.Edge.Length != 3) this.Edge = [0, 0, 0];
        if (this.Recoveries.Length != 4) this.Recoveries = new bool[4];
        if (this.Progress.Length != 4) this.Progress = new bool[4];
        for (var i = 0; i < 3; i++)
        {
            this.Max[i] = Math.Clamp(this.Max[i], 0, 99);
            this.Cur[i] = Math.Clamp(this.Cur[i], 0, this.Max[i]);
            this.Edge[i] = Math.Clamp(this.Edge[i], 0, 6);
        }
    }

    /// <summary>La fiche au format du chapitre 11, à coller dans Discord.</summary>
    public string ToDiscord()
    {
        static string Box(bool b) => b ? "☑" : "☐";
        var sb = new StringBuilder();
        sb.AppendLine($"**Nom :** {this.Name}");
        sb.AppendLine($"*Je suis un·e {this.Type} {this.Descriptor} qui {this.Concept}.*");
        sb.AppendLine($"**Peuple :** {this.Peuple}   |   **Rang :** {this.Rank}   |   **XP :** {this.Xp}");
        sb.AppendLine("**Réserves** (actuel / max)");
        for (var i = 0; i < 3; i++)
            sb.AppendLine($"{Rules.PoolNames[i]} : {this.Cur[i]} / {this.Max[i]}   |   Maîtrise : {this.Edge[i]}");
        sb.AppendLine($"**Effort :** {this.Effort}");
        sb.AppendLine($"**Arme :** {this.Weapon} ({this.WeaponDamage} dégâts)   |   **Armure :** {this.Armor}   |   **Bouclier :** {(this.Shield ? "oui" : "non")}");
        var skills = new List<string>();
        foreach (var s in this.Skills)
            if (s.Name.Trim().Length > 0) skills.Add($"{s.Name.Trim()} ({(s.Level >= 2 ? "S" : "E")})");
        sb.AppendLine($"**Compétences :** {string.Join(", ", skills)}");
        var mods = new List<string>();
        foreach (var m in this.Modifiers)
            if (m.Name.Trim().Length > 0) mods.Add($"{m.Name.Trim()} ({m.Summary()})");
        if (mods.Count > 0) sb.AppendLine($"**Facilités :** {string.Join(" ; ", mods)}");
        sb.AppendLine($"**Point faible :** {this.Weakness}");
        sb.AppendLine($"**Aptitudes de Voie :** {this.TypeAbilities.Replace("\n", " ; ")}");
        var origin = Vocations.Normalize(this.VocationOrigin);
        var manner = Vocations.MannerIndex(this.Poste);
        var attack = manner >= 0 ? Rules.PoolNames[Vocations.Manners[manner].Pool] : "______";
        sb.AppendLine($"**Vocation :** qui {this.Concept}{(origin.Length > 0 ? $" ({origin})" : "")} · {this.Poste} · j'attaque en {attack}");
        var signature = this.TraitName.Trim().Length > 0 && this.TraitName.Trim() != this.TraitCatalog ? $"{this.TraitName.Trim()} ({this.TraitCatalog})" : this.TraitCatalog;
        var power = this.PowerName.Trim().Length > 0 && this.PowerName.Trim() != this.PowerCatalog ? $"{this.PowerName.Trim()} ({this.PowerCatalog})" : this.PowerCatalog;
        sb.AppendLine($"> Signature : {signature}{(this.TraitDesc.Trim().Length > 0 ? " — " + this.TraitDesc.Trim() : "")}");
        sb.AppendLine($"> Grand pouvoir (Rang 3) : {power}{(this.PowerDesc.Trim().Length > 0 ? " — " + this.PowerDesc.Trim() : "")}   {Box(this.PowerUsed)} utilisé");
        sb.AppendLine($"> Techniques : {this.PosteAbilities.Replace("\n", " ; ")}");
        sb.AppendLine($"**Éclats (2 max) :** {string.Join(", ", new[] { this.Eclat1, this.Eclat2 }.AsEnumerableNonEmpty())}");
        sb.AppendLine($"**Récupérations :** {Box(this.Recoveries[0])} action  {Box(this.Recoveries[1])} 10 min  {Box(this.Recoveries[2])} 1 h  {Box(this.Recoveries[3])} nuit");
        sb.Append($"**Progrès du Rang :** {Box(this.Progress[0])} Réserves  {Box(this.Progress[1])} Maîtrise  {Box(this.Progress[2])} Effort  {Box(this.Progress[3])} Compétence");
        return sb.ToString();
    }
}

internal static class EnumerableExt
{
    public static IEnumerable<string> AsEnumerableNonEmpty(this IEnumerable<string> src)
    {
        foreach (var s in src)
            if (!string.IsNullOrWhiteSpace(s)) yield return s.Trim();
    }
}
