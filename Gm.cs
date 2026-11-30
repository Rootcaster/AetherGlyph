using System;
using System.Collections.Generic;

namespace AetherGlyph;

[Serializable]
public class NpcPower
{
    public string Name = "";
    public string Desc = "";
    public bool Used;
}

/// <summary>Un ennemi ou un PNJ en combat. Niveau N : seuil N × 3, N dégâts, N × 3 PV.</summary>
[Serializable]
public class Npc
{
    public string Name = "Nouvel ennemi";
    public int Level = 3;
    public int Hp = 9;
    public int HpMax = 9;
    public int Damage = 3;
    public int Armor;
    public bool Boss;
    public string Target = "";
    /// <summary>Description facultative, envoyée juste avant l'annonce de l'attaque.</summary>
    public string AttackText = "";
    public List<NpcPower> Powers = [];
    public string Notes = "";

    // Saisie en cours dans l'interface.
    public int DamageInput;
    public bool IgnoreArmor;

    public int Threshold => this.Level * 3;

    /// <summary>Remet PV et dégâts aux valeurs du livre pour ce Niveau (boss : PV = N × 2 × joueurs, dégâts N + 2).</summary>
    public void ApplyLevel(int players)
    {
        this.Level = Math.Clamp(this.Level, 1, 10);
        this.HpMax = this.Boss ? this.Level * 2 * Math.Max(1, players) : this.Level * 3;
        this.Hp = this.HpMax;
        this.Damage = this.Boss ? this.Level + 2 : this.Level;
    }

    public void Clamp()
    {
        this.Level = Math.Clamp(this.Level, 1, 10);
        this.HpMax = Math.Clamp(this.HpMax, 1, 999);
        this.Hp = Math.Clamp(this.Hp, 0, this.HpMax);
        this.Damage = Math.Clamp(this.Damage, 0, 99);
        this.Armor = Math.Clamp(this.Armor, 0, 20);
        this.DamageInput = Math.Clamp(this.DamageInput, 0, 99);
        this.Powers ??= [];
    }

    public Npc Copy(string name)
    {
        var copy = new Npc
        {
            Name = name, Level = this.Level, Hp = this.HpMax, HpMax = this.HpMax, Damage = this.Damage,
            Armor = this.Armor, Boss = this.Boss, Notes = this.Notes,
        };
        foreach (var p in this.Powers) copy.Powers.Add(new NpcPower { Name = p.Name, Desc = p.Desc });
        return copy;
    }

    public string AttackLine(bool zone)
    {
        var stats = $"Niveau {this.Level}, seuil {this.Threshold}, {this.Damage} dégâts";
        if (zone) return $"{this.Name.Trim()} lance une attaque de zone ! [Défense de tout le groupe : {stats}]";
        var target = this.Target.Trim();
        return $"{this.Name.Trim()} attaque{(target.Length > 0 ? " " + target : "")} ! [Défense : {stats}]";
    }

    /// <summary>Balise à écrire dans la description : remplacée par la cible de l'attaque.</summary>
    public const string TargetTag = "{cible}";

    /// <summary>La description précédée du nom du PNJ et entourée des signes d'emote choisis, telle qu'elle part dans le chat.</summary>
    public string DescriptionText(int emoteStyle)
    {
        var name = this.Name.Trim();
        var target = this.Target.Trim().Length > 0 ? this.Target.Trim() : "sa cible";
        var lines = new List<string>();
        foreach (var raw in (this.AttackText ?? "").Replace("\r", "").Split('\n'))
        {
            var line = raw.Replace(TargetTag, target, StringComparison.OrdinalIgnoreCase).Trim();
            if (line.Length == 0) continue;
            if (lines.Count == 0 && name.Length > 0) line = $"{name} {line}";
            lines.Add(GmState.Emote(line, emoteStyle));
        }

        return string.Join("\n", lines);
    }

    public string TargetLine() => $"{this.Name.Trim()} [Pour l'attaquer : Niveau {this.Level}, seuil {this.Threshold}]";
}

/// <summary>Un joueur dans l'ordre d'initiative.</summary>
[Serializable]
public class InitPlayer
{
    public string Name = "";
    /// <summary>Jet d'initiative réussi : agit avant les PNJ. Sinon, après eux.</summary>
    public bool Before;
}

[Serializable]
public class GmNote
{
    public string Title = "Nouvelle note";
    public string Body = "";
}

/// <summary>Tout ce que le MJ garde d'une séance à l'autre.</summary>
[Serializable]
public class GmState
{
    public List<Npc> Npcs = [];
    public int Round = 1;
    public int Players = 4;
    public int Transcendence;
    public int NewLevel = 3;

    /// <summary>Fiches des joueurs, importées par code et mises à jour depuis le chat.</summary>
    public List<PlayerSheet> Party = [];

    /// <summary>Joueurs inscrits dans l'ordre d'initiative ; les PNJ encore debout s'y ajoutent tout seuls.</summary>
    public List<InitPlayer> InitPlayers = [];
    /// <summary>Signes autour des descriptions de PNJ : 0 aucun, 1 *…*, 2 &lt;…&gt;, 3 […].</summary>
    public int EmoteStyle;

    public static readonly string[] EmoteStyles = ["Aucun signe", "*texte*", "<texte>", "[texte]"];

    public static string Emote(string text, int style) => style switch
    {
        1 => $"*{text}*",
        2 => $"<{text}>",
        3 => $"[{text}]",
        _ => text,
    };

    /// <summary>Rang, dans l'ordre d'initiative, de celui qui agit en ce moment.</summary>
    public int InitCurrent;

    public List<GmNote> Notes = [];
    public int ActiveNote;

    public string SceneText = "";
    public int SceneDifficulty = 3;
    /// <summary>0 Puissance, 1 Célérité, 2 Éther, 3 au choix du joueur.</summary>
    public int ScenePool;

    /// <summary>Noms des personnages joueurs connus : ceux de l'initiative, puis ceux des fiches importées.</summary>
    public List<string> PlayerNames()
    {
        var names = new List<string>();
        void Add(string name)
        {
            name = name.Trim();
            if (name.Length > 0 && !names.Exists(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase))) names.Add(name);
        }

        foreach (var p in this.InitPlayers ??= []) Add(p.Name);
        foreach (var pl in this.Party) Add(pl.Sheet.Name.Trim().Length > 0 ? pl.Sheet.Name : pl.Owner);
        return names;
    }

    /// <summary>Ordre d'initiative : les joueurs qui ont réussi leur jet, puis les PNJ encore debout, puis les autres joueurs.</summary>
    public List<(string Name, bool IsNpc)> InitiativeOrder()
    {
        var order = new List<(string Name, bool IsNpc)>();
        this.InitPlayers ??= [];
        foreach (var p in this.InitPlayers)
            if (p.Before && p.Name.Trim().Length > 0) order.Add((p.Name.Trim(), false));
        foreach (var n in this.Npcs)
            if (n.Hp > 0 && n.Name.Trim().Length > 0) order.Add((n.Name.Trim(), true));
        foreach (var p in this.InitPlayers)
            if (!p.Before && p.Name.Trim().Length > 0) order.Add((p.Name.Trim(), false));
        return order;
    }

    public string InitiativeLine()
    {
        var before = new List<string>();
        var after = new List<string>();
        var npcs = new List<string>();
        foreach (var p in this.InitPlayers ??= [])
            if (p.Name.Trim().Length > 0) (p.Before ? before : after).Add(p.Name.Trim());
        foreach (var n in this.Npcs)
            if (n.Hp > 0 && n.Name.Trim().Length > 0) npcs.Add(n.Name.Trim());
        var parts = new List<string>();
        if (before.Count > 0) parts.Add($"Avant les PNJ : {string.Join(", ", before)}");
        if (npcs.Count > 0) parts.Add($"PNJ : {string.Join(", ", npcs)}");
        if (after.Count > 0) parts.Add($"Après les PNJ : {string.Join(", ", after)}");
        return $"[Initiative · Tour {this.Round}] {string.Join(" · ", parts)}";
    }

    /// <summary>Passe au suivant (ou revient au précédent) ; après le dernier, un nouveau tour commence.</summary>
    public void InitiativeStep(int step)
    {
        var count = this.InitiativeOrder().Count;
        if (count == 0) return;
        this.InitCurrent = Math.Clamp(this.InitCurrent, 0, count - 1) + step;
        if (this.InitCurrent >= count)
        {
            this.InitCurrent = 0;
            this.Round++;
        }
        else if (this.InitCurrent < 0)
        {
            this.InitCurrent = this.Round > 1 ? count - 1 : 0;
            if (this.Round > 1) this.Round--;
        }
    }

    /// <summary>Annonce de celui qui agit, avec le nom du suivant.</summary>
    public string ActingLine()
    {
        var order = this.InitiativeOrder();
        if (order.Count == 0) return "";
        var at = Math.Clamp(this.InitCurrent, 0, order.Count - 1);
        var line = $"[Tour {this.Round}] C'est à {order[at].Name} d'agir !";
        if (order.Count > 1) line += $" Ensuite : {order[(at + 1) % order.Count].Name}.";
        return line;
    }

    public static string RollLine(int pool, int difficulty)
    {
        var who = pool is >= 0 and < 3 ? Rules.RollNames[pool] : "Jet au choix";
        if (difficulty <= 0) return $"[{who} : Difficulté 0, réussite automatique]";
        var line = $"{who} : Difficulté {difficulty}, seuil {difficulty * 3}";
        return difficulty >= 7 ? $"[{line}, à baisser avant de lancer]" : $"[{line}]";
    }
}
