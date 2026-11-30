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

    public string TargetLine() => $"{this.Name.Trim()} [Pour l'attaquer : Niveau {this.Level}, seuil {this.Threshold}]";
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

    public List<GmNote> Notes = [];
    public int ActiveNote;

    public string SceneText = "";
    public int SceneDifficulty = 3;
    /// <summary>0 Puissance, 1 Célérité, 2 Éther, 3 au choix du joueur.</summary>
    public int ScenePool;

    public static string RollLine(int pool, int difficulty)
    {
        var who = pool is >= 0 and < 3 ? Rules.RollNames[pool] : "Jet au choix";
        if (difficulty <= 0) return $"[{who} : Difficulté 0, réussite automatique]";
        var line = $"{who} : Difficulté {difficulty}, seuil {difficulty * 3}";
        return difficulty >= 7 ? $"[{line}, à baisser avant de lancer]" : $"[{line}]";
    }
}
