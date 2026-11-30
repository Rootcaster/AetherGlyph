using System;
using System.Collections.Generic;
using Dalamud.Configuration;

namespace AetherGlyph;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;

    public List<Character> Characters = [];
    public int Active;

    /// <summary>Index dans <see cref="Roller.Channels"/>. 0 = Groupe.</summary>
    public int Channel;
    /// <summary>Vrai : dé du jeu (/dice), infalsifiable. Faux : dé tiré par le plugin.</summary>
    public bool UseGameDice = true;
    /// <summary>Annonce Réussite / Échec dans le canal après le dé du jeu.</summary>
    public bool PostVerdict = true;
    /// <summary>Lit « Diff N » dans le chat pour préremplir la Difficulté.</summary>
    public bool DetectGmDifficulty = true;
    /// <summary>Si rempli, seule cette personne peut annoncer la Difficulté.</summary>
    public string GmName = "";

    /// <summary>Secondes entre deux messages du plugin. Le jeu refuse les messages trop rapprochés.</summary>
    public float SendDelay = 1.0f;
    /// <summary>Secondes entre deux messages en /dire, où le jeu est plus strict.</summary>
    public float SayDelay = 3.0f;

    /// <summary>Ajoute les Réserves au résultat des jets, pour que le plugin du MJ suive la fiche.</summary>
    public bool ShareState = true;

    /// <summary>0 = Joueur, 1 = Maître du jeu.</summary>
    public int Role;
    /// <summary>Vrai : ne plus demander le rôle à l'ouverture.</summary>
    public bool RememberRole;
    public GmState Gm = new();

    // Jamais enregistrée : sinon, à chaque chargement, la copie écrite dans le fichier était rajoutée
    // à la fiche active, et ses compétences et facilités doublaient.
    [Newtonsoft.Json.JsonIgnore]
    public Character ActiveCharacter
    {
        get
        {
            if (this.Characters.Count == 0) this.Characters.Add(new Character());
            this.Active = Math.Clamp(this.Active, 0, this.Characters.Count - 1);
            return this.Characters[this.Active];
        }
    }

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
