using System;
using System.Text;

namespace AetherGlyph;

/// <summary>Une manière de se battre : Réserve d'attaque et quatre techniques (Rangs 1, 2, 4, 6).</summary>
public sealed record Manner(string Name, int Pool, string Role, string[] Techniques, string LegacyPoste);

/// <summary>Une des 46 Vocations : phrase, manière, capacité signature (Rang 1), grand pouvoir (Rang 3), job de FF14 (vide s'il n'y en a pas).</summary>
public sealed record Vocation(string Phrase, int Manner, string Signature, string Power, string Job);

/// <summary>Chapitres 5 et 6 du livre, édition des Vocations.</summary>
public static class Vocations
{
    public const string Custom = "Sur mesure";

    public static readonly int[] TechniqueRanks = [1, 2, 4, 6];

    public static readonly Manner[] Manners =
    [
        new("En première ligne", 0, "Tu attires les coups et tu protèges le groupe.",
        [
            "Provocation (1 Puissance) : un ennemi proche doit t'attaquer à son prochain tour. Ne prend pas ton action.",
            "Rempart (2 Puissance) : jusqu'à ton prochain tour, les défenses des alliés proches sont facilitées d'un cran.",
            "Couverture (2 Puissance) : hors de ton tour, prends à ta place un coup qui vient de toucher un allié proche.",
            "Invulnérabilité (6 Puissance, une fois par scène) : tu ignores tous les dégâts jusqu'à ton prochain tour.",
        ], "Tank"),
        new("Au chevet des autres", 2, "Tu rends des points et tu relèves tes alliés.",
        [
            "Soin (2 Éther) : jet d'Éther Difficulté 2. Un allié proche récupère /random 6 points. Chaque Soin déjà reçu par cet allié depuis sa dernière nuit ajoute 1 à la Difficulté.",
            "Guérison (2 Éther) : retire un état néfaste d'un allié (poison, entrave, cécité, sommeil).",
            "Soin de zone (5 Éther, une fois par scène) : jet d'Éther Difficulté 3. Chaque allié proche récupère /random 6 points, un seul tirage pour tous.",
            "Vie (6 Éther, une fois par scène) : relève un allié À terre ou Hors-jeu, qui récupère /random 6 + ton Rang points.",
        ], "Soigneur"),
        new("Au corps à corps", 0, "Tu frappes fort au contact.",
        [
            "Combo : +2 dégâts si tu attaques la même cible qu'à ton tour précédent.",
            "Ruée (1 Célérité) : traverse le champ de bataille et attaque dans le même tour.",
            "Mise à mort (3 Puissance) : +5 dégâts contre une cible mal en point (moitié des PV ou moins).",
            "Déchaînement (5 Puissance, une fois par scène) : deux attaques ce tour, deux jets séparés.",
        ], "DPS de mêlée"),
        new("À distance", 1, "Tu frappes de loin et tu soutiens les autres.",
        [
            "Harcèlement : attaque facilitée d'un cran contre un ennemi déjà engagé au contact par un allié.",
            "Soutien (2 Célérité) : un allié fait +2 dégâts jusqu'à ton prochain tour. Ne prend pas ton action.",
            "Tir entravant (3 Célérité) : en plus des dégâts, les défenses contre la cible sont facilitées d'un cran pendant un tour.",
            "Final (5 Célérité, une fois par scène) : la prochaine action de chaque allié est facilitée de deux crans.",
        ], "DPS à distance"),
        new("Par l'éther", 2, "Tu lances des sorts.",
        [
            "Affinité : choisis un élément. Tes sorts de cet élément font +1 dégât.",
            "Incantation posée : tes sorts font +3 dégâts à chaque tour où tu ne te déplaces pas.",
            "Déflagration de zone (4 Éther) : ton sort touche tous les ennemis d'une zone, un seul jet contre le Niveau le plus haut.",
            "Cataclysme (7 Éther, une fois par scène) : 10 dégâts à une cible, Armure ignorée.",
        ], "DPS magique"),
    ];

    public static readonly Vocation[] All =
    [
        new("qui se dresse en rempart", 0, "Intervention", "Rempart de groupe", "Paladin"),
        new("qui se nourrit du combat", 0, "Regain", "Coup imparable", "Guerrier"),
        new("qui fait de l'ombre un bouclier", 0, "Écran", "Dernier souffle", "Chevalier noir"),
        new("qui frappe à la poudre", 0, "Charges", "Recharge", "Pistosabreur"),
        new("qui veille sur les siens", 1, "Soin renforcé", "Grand soin", "Mage blanc"),
        new("qui commande un esprit gardien", 1, "Compagnon protecteur", "Bouclier de groupe", "Érudit"),
        new("qui lit le destin", 1, "Tirage", "Main du destin", "Astromancien"),
        new("qui soigne en frappant", 1, "Soin protecteur", "Onde de soin", "Sage"),
        new("qui n'a besoin d'aucune arme", 2, "Arme légère experte", "Coup puissant", "Moine"),
        new("qui fond du ciel", 2, "Bond", "Perce-armure", "Chevalier dragon"),
        new("qui frappe depuis l'ombre", 2, "Opportuniste", "Ouverture", "Ninja"),
        new("qui attend l'instant parfait", 2, "Élan", "Parade parfaite", "Samouraï"),
        new("qui moissonne les âmes", 2, "Surcharge", "Frappe vampirique", "Faucheur"),
        new("qui manie deux lames", 2, "Coup du sort", "Frappe assurée", "Rôdeur vipère"),
        new("qui galvanise par son chant", 3, "Aura", "Crescendo", "Barde"),
        new("qui construit des machines", 3, "Automate", "Double action", "Machiniste"),
        new("qui danse avec un partenaire", 3, "Binôme", "Voile", "Danseur"),
        new("qui porte un halo de feu", 4, "Montée en puissance", "Déflagration", "Mage noir"),
        new("qui commande un familier", 4, "Compagnon à formes", "Frappe de zone", "Invocateur"),
        new("qui mêle la lame et le sort", 4, "Double style", "Relève", "Mage rouge"),
        new("qui peint ses sortilèges", 4, "Préparations", "Coup imparable", "Pictomancien"),

        // Vocations sans job attitré.
        new("qui ne recule jamais", 0, "Dos au mur", "Inébranlable", ""),
        new("qui a juré de protéger quelqu'un", 0, "Serment", "Sacrifice", ""),
        new("qui lève des murs", 0, "Muraille", "Forteresse", ""),
        new("qui rend coup pour coup", 0, "Riposte", "Représailles", ""),
        new("qui fait corps avec la pierre", 0, "Peau de pierre", "Statue", ""),
        new("qui brasse des remèdes", 1, "Fioles", "Panacée", ""),
        new("qui partage sa propre vie", 1, "Transfusion", "Lien vital", ""),
        new("qui prie pour les siens", 1, "Bénédiction", "Miracle", ""),
        new("qui chante pour apaiser", 1, "Berceuse", "Hymne", ""),
        new("qui lit les corps", 1, "Diagnostic", "Chirurgie de guerre", ""),
        new("qui entre en rage", 2, "Rage", "Furie", ""),
        new("qui chasse les monstres", 2, "Proie", "Hallali", ""),
        new("qui frappe et disparaît", 2, "Insaisissable", "Volte", ""),
        new("qui manie une arme démesurée", 2, "Arme démesurée", "Fauchage", ""),
        new("qui cherche le duel", 2, "Défi", "Botte secrète", ""),
        new("qui ne rate jamais sa cible", 3, "Visée", "Tir parfait", ""),
        new("qui pose des pièges", 3, "Piège", "Terrain piégé", ""),
        new("qui dresse une bête", 3, "Bête dressée", "Curée", ""),
        new("qui lance tout ce qui lui tombe sous la main", 3, "Projectiles", "Bombardement", ""),
        new("qui mène les autres", 3, "Ordre", "À mon signal", ""),
        new("qui commande aux tempêtes", 4, "Arc électrique", "Foudre en chaîne", ""),
        new("qui tisse des illusions", 4, "Leurre", "Mirage", ""),
        new("qui paie ses sorts de son sang", 4, "Pacte de sang", "Offrande", ""),
        new("qui gèle ce qu'il touche", 4, "Givre", "Prison de glace", ""),
        new("qui vole la force des autres", 4, "Siphon", "Drain", ""),
    ];

    /// <summary>Les sept grands pouvoirs qui ne marchent qu'avec leur signature.</summary>
    private static readonly (string Power, string Signature)[] PowerNeeds =
    [
        ("Curée", "Bête dressée"),
        ("Bouclier de groupe", "Compagnon protecteur"),
        ("Recharge", "Charges"),
        ("Déflagration", "Montée en puissance"),
        ("Frappe assurée", "Coup du sort"),
        ("Crescendo", "Aura"),
        ("Main du destin", "Tirage"),
    ];

    public static string[] MannerNames()
    {
        var names = new string[Manners.Length];
        for (var i = 0; i < Manners.Length; i++) names[i] = Manners[i].Name;
        return names;
    }

    /// <summary>Index de la manière, à partir de son nom ou d'un ancien nom de poste (Tank, Soigneur, DPS…). −1 si inconnu.</summary>
    public static int MannerIndex(string? name)
    {
        name = (name ?? "").Trim();
        if (name.Length == 0) return -1;
        for (var i = 0; i < Manners.Length; i++)
            if (name.Equals(Manners[i].Name, StringComparison.OrdinalIgnoreCase)
                || name.Equals(Manners[i].LegacyPoste, StringComparison.OrdinalIgnoreCase)) return i;
        if (name.Contains("tank", StringComparison.OrdinalIgnoreCase)) return 0;
        if (name.Contains("soign", StringComparison.OrdinalIgnoreCase)) return 1;
        if (name.Contains("mêlée", StringComparison.OrdinalIgnoreCase) || name.Contains("melee", StringComparison.OrdinalIgnoreCase)) return 2;
        if (name.Contains("distance", StringComparison.OrdinalIgnoreCase)) return 3;
        if (name.Contains("magi", StringComparison.OrdinalIgnoreCase)) return 4;
        return -1;
    }

    /// <summary>Convertit un ancien poste en manière de se battre ; laisse le reste tel quel.</summary>
    public static string Migrate(string? poste)
    {
        var i = MannerIndex(poste);
        return i >= 0 ? Manners[i].Name : (poste ?? "").Trim();
    }

    /// <summary>La signature demande d'avoir Soin, donc la manière « Au chevet des autres ».</summary>
    public static bool NeedsSoin(string signature) =>
        signature.Equals("Soin renforcé", StringComparison.OrdinalIgnoreCase)
        || signature.Equals("Soin protecteur", StringComparison.OrdinalIgnoreCase)
        || signature.Equals("Diagnostic", StringComparison.OrdinalIgnoreCase);

    /// <summary>Signature exigée par ce grand pouvoir, ou chaîne vide.</summary>
    public static string RequiredSignature(string power)
    {
        foreach (var (p, s) in PowerNeeds)
            if (p.Equals(power, StringComparison.OrdinalIgnoreCase)) return s;
        return "";
    }

    /// <summary>Les techniques de la manière débloquées à ce Rang, une par ligne.</summary>
    public static string TechniquesText(int manner, int rank)
    {
        if (manner < 0 || manner >= Manners.Length) return "";
        var sb = new StringBuilder();
        for (var k = 0; k < TechniqueRanks.Length; k++)
        {
            if (TechniqueRanks[k] > rank) break;
            if (sb.Length > 0) sb.Append('\n');
            sb.Append(Manners[manner].Techniques[k]);
        }

        return sb.ToString();
    }

    public static Vocation? Find(string origin)
    {
        origin = Normalize(origin);
        foreach (var v in All)
            if (v.Phrase.Equals(origin, StringComparison.OrdinalIgnoreCase)) return v;
        return null;
    }

    /// <summary>« … qui commande un familier » et « qui commande un familier » désignent la même Vocation.</summary>
    public static string Normalize(string? phrase) => (phrase ?? "").Trim().TrimStart('…', '.', ' ').Trim();

    /// <summary>Applique une Vocation du livre à la fiche : manière, signature, grand pouvoir, techniques.</summary>
    public static void Apply(Character c, Vocation v)
    {
        var previous = Normalize(c.VocationOrigin);
        var phrase = Normalize(c.Concept);
        if (phrase.StartsWith("qui ", StringComparison.OrdinalIgnoreCase)) phrase = phrase[4..];
        // On ne remplace la phrase du joueur que si elle était vide ou restée celle de l'ancienne Vocation.
        if (phrase.Length == 0 || ("qui " + phrase).Equals(previous, StringComparison.OrdinalIgnoreCase)) c.Concept = v.Phrase[4..];
        c.VocationOrigin = v.Phrase;
        c.Poste = Manners[v.Manner].Name;
        c.TraitCatalog = v.Signature;
        c.PowerCatalog = v.Power;
        c.PosteAbilities = TechniquesText(v.Manner, c.Rank);
    }
}
