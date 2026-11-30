using System;

namespace AetherGlyph;

/// <summary>Chiffres du livre de règles AetherGlyph.</summary>
public static class Rules
{
    public static readonly string[] PoolNames = ["Puissance", "Célérité", "Éther"];
    /// <summary>« Jet de Puissance », « Jet de Célérité », « Jet d'Éther ».</summary>
    public static readonly string[] RollNames = ["Jet de Puissance", "Jet de Célérité", "Jet d'Éther"];
    public static readonly string[] Types = ["Bretteur", "Arcaniste", "Éclaireur", "Stratège"];
    public static readonly string[] RecoveryNames = ["Une action", "10 minutes", "1 heure", "Nuit de repos"];
    public static readonly string[] ProgressNames = ["Réserves", "Maîtrise", "Effort", "Compétence"];

    /// <summary>Réserves de départ par Type (Puissance, Célérité, Éther) et Réserve de Maîtrise 1 (−1 = au choix).</summary>
    public static readonly (int[] Pools, int Edge)[] TypeStart =
    [
        ([11, 10, 7], 0),
        ([7, 9, 12], 2),
        ([9, 11, 8], 1),
        ([8, 9, 11], -1),
    ];

    public static readonly (string Name, string Pool, string Skill, string Weakness)[] Descriptors =
    [
        ("Robuste", "Puissance", "Athlétisme", "Discrétion"),
        ("Vif", "Célérité", "Acrobaties", "Érudition"),
        ("Érudit", "Éther", "Érudition", "Athlétisme"),
        ("Charmeur", "Éther", "Persuasion", "Intimidation"),
        ("Téméraire", "Célérité", "Initiative", "Repérer pièges et embuscades"),
        ("Méfiant", "Célérité", "Perception", "Persuasion"),
        ("Endurci", "Puissance", "Survie", "Étiquette et mondanités"),
        ("Mystique", "Éther", "Éthérologie", "Mécanique et magitek"),
        ("Ingénieux", "Éther", "Mécanique", "Intimidation"),
        ("Honorable", "Puissance", "Résister à la peur", "Tromperie"),
        ("Curieux", "Éther", "Investigation", "Initiative"),
        ("Farouche", "Puissance", "Intimidation", "Persuasion"),
        ("Rusé", "Célérité", "Tromperie", "Résister à la peur"),
        ("Discret", "Célérité", "Discrétion", "Intimidation"),
        ("Dévoué", "Puissance", "Médecine", "Tromperie"),
        ("Flegmatique", "Éther", "Sang-froid", "Initiative"),
        ("Jovial", "Éther", "Fêtes et mondanités", "Discrétion"),
        ("Vagabond", "Célérité", "Orientation et voyage", "Érudition"),
        ("Fier", "Puissance", "Commandement", "Discrétion"),
        ("Chanceux", "Célérité", "Jeux et paris", "Perception"),
    ];

    public static readonly (string Name, string Effect)[] Traits =
    [
        ("Intervention", "Une fois par tour, un allié proche qui rate sa défense prend 2 dégâts de moins"),
        ("Écran", "2 Éther : réduit de 3 un coup que tu viens de recevoir"),
        ("Regain", "Chaque attaque qui touche te rend 2 points"),
        ("Soin renforcé", "Tes Soins rendent 2 points de plus. Demande d'avoir Soin"),
        ("Soin protecteur", "Chaque Soin réussi pose un bouclier de 3 points sur la cible, et une attaque qui touche rend 2 points à un allié. Demande d'avoir Soin"),
        ("Tirage", "À chaque tour, /random 3 gratuit pour un allié. 1 : +2 dégâts à sa prochaine attaque. 2 : sa prochaine défense facilitée. 3 : il récupère 2 points"),
        ("Compagnon protecteur", "2 Éther, une fois par tour : bouclier de 3 points sur un allié qui n'en a pas"),
        ("Compagnon à formes", "Une forme au choix par tour : offensive (+2 dégâts), défensive (bouclier de 2) ou dispersée (seconde cible, 2 dégâts)"),
        ("Automate", "3 Célérité, une fois par scène : 2 dégâts automatiques par tour pendant 3 tours"),
        ("Charges", "Un /random de 15 ou plus en attaque donne une charge (2 max). En dépenser une après une touche : +4 dégâts"),
        ("Élan", "Chaque touche donne un jeton. À 2 jetons, la touche suivante fait +5 dégâts et les consomme"),
        ("Montée en puissance", "+2 dégâts par attaque consécutive du même type, jusqu'à +4. Retombe à 0 si tu fais autre chose"),
        ("Double style", "Chaque attaque à distance donne 1 point (2 max). À 2 points, tu peux fondre au contact : attaque facilitée d'un cran, +6 dégâts, puis recul gratuit. Tu connais aussi Soin, en Difficulté 3"),
        ("Arme légère experte", "Tes armes légères, poings compris, font 4 dégâts au lieu de 2 et gardent leur cran de facilité"),
        ("Bond", "1 Célérité : +1 dégât, et ta prochaine défense est facilitée d'un cran"),
        ("Opportuniste", "+2 dégâts contre un ennemi occupé par un autre que toi"),
        ("Surcharge", "2 Éther : +2 dégâts sur une attaque"),
        ("Coup du sort", "+3 dégâts si le /random qui touche est pair"),
        ("Aura", "Tant que tu n'es pas À terre, chaque allié fait +1 dégât"),
        ("Binôme", "Choisis un allié. Quand tu touches, sa prochaine attaque fait +3 dégâts"),
        ("Préparations", "Une fois par scène chacune : +3 dégâts sur une attaque ; tout le groupe fait +1 dégât pendant un tour"),
        ("Dos au mur", "Quand une de tes Réserves est sous la moitié, tes défenses sont facilitées d'un cran et tu gagnes +1 Armure"),
        ("Serment", "Choisis un allié en début de scène. Tant que tu es proche de lui, ses défenses sont facilitées d'un cran"),
        ("Muraille", "2 Puissance, une fois par tour, en plus de ton action : un allié proche gagne +2 Armure contre le prochain coup qu'il reçoit"),
        ("Riposte", "Une fois par tour, quand tu réussis une défense, l'attaquant prend 1 dégât"),
        ("Peau de pierre", "+1 Armure"),
        ("Fioles", "Deux fioles par scène. En donner une ne prend pas d'action et rend 3 points à un allié proche"),
        ("Transfusion", "Dépense 2 de tes points pour en rendre 5 à un allié proche, sans jet"),
        ("Bénédiction", "Une fois par scène et par allié, cet allié relance un jet de défense raté"),
        ("Berceuse", "À chaque tour, l'allié le plus blessé récupère 1 point"),
        ("Diagnostic", "Tes Soins sont facilités d'un cran et rendent 1 point de plus. Demande d'avoir Soin"),
        ("Rage", "+2 dégâts quand une de tes Réserves est sous la moitié"),
        ("Proie", "+2 dégâts contre l'ennemi du plus haut Niveau présent"),
        ("Insaisissable", "Après une attaque qui touche, ta prochaine défense est facilitée d'un cran"),
        ("Arme démesurée", "+2 dégâts, mais tes défenses sont compliquées d'un cran"),
        ("Défi", "Désigne un ennemi. Tes défenses contre lui sont facilitées d'un cran"),
        ("Visée", "Si tu ne t'es pas déplacé ce tour, ton attaque est facilitée d'un cran"),
        ("Piège", "2 Célérité, une fois par tour, en plus de ton action : le premier ennemi qui attaque un allié au contact prend 2 dégâts"),
        ("Bête dressée", "Ta bête mord la cible que tu touches : +2 dégâts"),
        ("Projectiles", "Quand tu touches, 1 dégât à chaque autre ennemi proche. Si ta cible est seule, +1 dégât"),
        ("Ordre", "À chaque tour, en plus de ton action, la prochaine action d'un allié proche est facilitée d'un cran"),
        ("Arc électrique", "Quand ton sort touche, 3 dégâts à un second ennemi proche. Si ta cible est seule, +1 dégât"),
        ("Leurre", "2 Éther, une fois par tour, en plus de ton action : la prochaine défense d'un allié, ou la tienne, est facilitée de 2 crans"),
        ("Pacte de sang", "Dépense 1 point de Puissance ou de Célérité : +2 dégâts sur un sort"),
        ("Givre", "Un ennemi touché par ton sort fait 2 dégâts de moins à sa prochaine attaque"),
        ("Siphon", "Quand ton sort touche, tu récupères 2 points"),
    ];

    public static readonly (string Name, string Effect)[] Powers =
    [
        ("Rempart de groupe", "Pendant un tour, les défenses du groupe sont facilitées de 2 crans"),
        ("Voile", "Le groupe prend 2 dégâts de moins sur chaque coup pendant un tour"),
        ("Bouclier de groupe", "Bouclier de 3 points sur chaque allié (demande la signature Compagnon protecteur)"),
        ("Parade parfaite", "Annule un coup que tu viens de recevoir"),
        ("Dernier souffle", "Au moment de tomber À terre, tu restes debout ; tes Réserves à 0 remontent à 3"),
        ("Grand soin", "Rend 8 points à un allié, sans jet"),
        ("Onde de soin", "Une attaque qui rend aussi 3 points à chaque allié"),
        ("Relève", "Relève un allié À terre, qui récupère /random 6 + son Rang"),
        ("Coup imparable", "Une attaque qui touche sans jet, +4 dégâts"),
        ("Coup puissant", "+6 dégâts sur une attaque"),
        ("Perce-armure", "+4 dégâts, Armure ignorée"),
        ("Frappe vampirique", "+5 dégâts et 3 points récupérés"),
        ("Double action", "Deux attaques dans le même tour"),
        ("Frappe de zone", "3 dégâts automatiques à tous les ennemis, en plus de ton action"),
        ("Recharge", "Gagne 2 charges d'un coup (demande la signature Charges)"),
        ("Déflagration", "À +4 de Montée en puissance : +8 dégâts de plus, puis retour à 0 (demande la signature Montée en puissance)"),
        ("Frappe assurée", "Une attaque facilitée d'un cran dont le bonus de Coup du sort est garanti (demande la signature Coup du sort)"),
        ("Ouverture", "La prochaine attaque de chaque allié est facilitée d'un cran"),
        ("Crescendo", "Ton Aura passe à +3 pendant un tour (demande la signature Aura)"),
        ("Main du destin", "Tu choisis le résultat de ton Tirage et tu l'appliques à tout le groupe (demande la signature Tirage)"),
        ("Inébranlable", "Jusqu'à ton prochain tour, aucun coup ne peut te faire tomber À terre : une Réserve qui tomberait à 0 reste à 1"),
        ("Sacrifice", "Pendant un tour, tu prends à sa place tous les coups que reçoit un allié proche. Ton Armure s'applique"),
        ("Forteresse", "Pendant un tour, l'allié que tu désignes ne peut subir aucun dégât"),
        ("Représailles", "Pendant un tour, chaque ennemi qui te touche prend 3 dégâts"),
        ("Statue", "+4 Armure pendant un tour"),
        ("Panacée", "Retire tous les états néfastes d'un allié et lui rend 6 points, sans jet"),
        ("Lien vital", "Pendant un tour, tu prends pour toi la moitié des dégâts que subit un allié"),
        ("Miracle", "Un allié qui tombe À terre se relève aussitôt avec 4 points"),
        ("Hymne", "Chaque allié récupère 4 points, sans jet"),
        ("Chirurgie de guerre", "Relève un allié À terre, qui récupère /random 6 + 6 points"),
        ("Furie", "+3 dégâts jusqu'à la fin du combat, mais tes défenses sont compliquées d'un cran"),
        ("Hallali", "+8 dégâts contre une cible à la moitié de ses PV ou moins"),
        ("Volte", "Esquive sans jet un coup que tu viens de recevoir et riposte par une attaque gratuite"),
        ("Fauchage", "Une attaque qui touche tous les ennemis au contact, un seul jet"),
        ("Botte secrète", "Une attaque facilitée de 2 crans, +2 dégâts"),
        ("Tir parfait", "Un tir qui touche sans jet, Armure ignorée"),
        ("Terrain piégé", "Pendant un tour, chaque ennemi qui attaque au contact prend 3 dégâts"),
        ("Curée", "Ta bête plaque un ennemi. Pendant un tour, toutes les défenses contre lui sont facilitées de 2 crans (demande la signature Bête dressée)"),
        ("Bombardement", "4 dégâts automatiques à tous les ennemis, en plus de ton action"),
        ("À mon signal", "Un allié agit une seconde fois ce tour"),
        ("Foudre en chaîne", "4 dégâts automatiques à tous les ennemis, en plus de ton action"),
        ("Mirage", "Pendant un tour, chaque ennemi rate sa première attaque"),
        ("Offrande", "Perds 3 points : +6 dégâts sur un sort"),
        ("Prison de glace", "Un ennemi fait moitié dégâts pendant un tour"),
        ("Drain", "Ton sort ignore l'Armure et te rend autant de points qu'il inflige de dégâts"),
    ];

    /// <summary>Coût de N niveaux d'Effort : 3, 5, 7… +1 par niveau si Affaibli, +1 par niveau si tenue trop lourde (Célérité).</summary>
    public static int EffortCost(int levels, bool weakened, bool overArmored)
    {
        if (levels <= 0) return 0;
        return 1 + (2 * levels) + (weakened ? levels : 0) + (overArmored ? levels : 0);
    }

    public static readonly string[] ModeNames = ["Action", "Attaque", "Défense"];
    public static readonly string[] ModifierKinds = ["Entraînement", "Atout", "Aptitude"];
    public static readonly string[] ModifierModes = ["Tous", "Action", "Attaque", "Défense"];

    /// <summary>Réserve d'attaque de la manière de se battre (accepte aussi un ancien nom de poste).</summary>
    public static int AttackPool(string manner)
    {
        var i = Vocations.MannerIndex(manner);
        return i >= 0 ? Vocations.Manners[i].Pool : 0;
    }

    /// <summary>Dégâts bonus d'une attaque réussie sur 17 à 20 (+1 seulement si Affaibli).</summary>
    public static int SpecialDamage(int roll, bool weakened)
    {
        if (roll < 17) return 0;
        return weakened ? 1 : roll - 16;
    }

    /// <summary>Texte du bonus d'un résultat réussi de 17 à 20.</summary>
    public static string SpecialText(int roll, bool weakened)
    {
        if (roll == 20)
            return weakened
                ? "20 : +1 dégât (Affaibli), points dépensés remboursés"
                : "20 : effet majeur (+4 dégâts ou gros avantage), points dépensés remboursés";
        if (roll >= 17 && weakened) return $"{roll} : +1 dégât (Affaibli)";
        return roll switch
        {
            17 => "17 : +1 dégât",
            18 => "18 : +2 dégâts",
            19 => "19 : effet mineur (+3 dégâts ou petit avantage)",
            _ => "",
        };
    }
}

/// <summary>Tout ce qui définit un jet avant de le lancer.</summary>
public sealed class RollPlan
{
    public string Action = "";
    /// <summary>0 Action, 1 Attaque (contre le Niveau de la cible), 2 Défense (contre le Niveau de l'attaquant).</summary>
    public int Mode;
    /// <summary>Attaque : dégâts de l'arme et bonus fixes (aptitudes, signature, grand pouvoir).</summary>
    public int WeaponDamage;
    public int BonusDamage;
    /// <summary>Défense : dégâts de l'attaque ennemie si le jet rate, avant Armure.</summary>
    public int IncomingDamage;
    public int Pool;
    public int GmDifficulty;
    public string SkillName = "";
    public int SkillSteps;
    /// <summary>Noms des atouts et aptitudes de la fiche cochés pour ce jet, repris dans l'annonce.</summary>
    public System.Collections.Generic.List<string> Extras = [];
    public int Assets;
    public int EffortSteps;
    public int EffortDamage;
    public int OtherEases;
    public bool WeakPoint;
    public int OtherHindrances;
    public int AbilityCost;

    public int FinalDifficulty;
    public int Threshold;
    public int Cost;
    public bool Weakened;

    public void Compute(Character c)
    {
        this.Weakened = c.Weakened;
        var eases = this.SkillSteps + this.Assets + this.EffortSteps + this.OtherEases;
        var hindrances = (this.WeakPoint ? 1 : 0) + this.OtherHindrances;
        this.FinalDifficulty = Math.Max(0, this.GmDifficulty - eases + hindrances);
        this.Threshold = this.FinalDifficulty * 3;
        var raw = Rules.EffortCost(this.EffortSteps + this.EffortDamage, this.Weakened, c.OverArmored && this.Pool == 1)
                  + Math.Max(0, this.AbilityCost);
        this.Cost = raw <= 0 ? 0 : Math.Max(0, raw - c.Edge[this.Pool]);
    }

    /// <summary>Attaque : dégâts avant l'Armure de la cible, pour un résultat de dé donné (0 = sans bonus du dé).</summary>
    public int AttackDamage(int roll) =>
        this.WeaponDamage + (this.EffortDamage * 3) + this.BonusDamage + Rules.SpecialDamage(roll, this.Weakened);

    /// <summary>La ligne qui sera annoncée, calculée pour l'afficher avant l'envoi.</summary>
    public string AnnouncePreview(Character c)
    {
        this.Compute(c);
        return this.Announce();
    }

    /// <summary>La ligne annoncée dans le chat, comme dans le livre : (Puissance · Diff 4 → 2 · seuil 6).</summary>
    public string Announce()
    {
        var parts = this.Mode == 0 ? Rules.PoolNames[this.Pool] : $"{Rules.ModeNames[this.Mode]} · {Rules.PoolNames[this.Pool]}";
        if (this.SkillSteps > 0 && this.SkillName.Length > 0) parts += $" · {this.SkillName}";
        foreach (var extra in this.Extras) parts += $" · {extra}";
        if (this.EffortSteps + this.EffortDamage > 0) parts += $" · Effort {this.EffortSteps + this.EffortDamage}";
        if (this.EffortDamage > 0) parts += $" (+{this.EffortDamage * 3} dégâts)";
        var word = this.Mode == 0 ? "Diff" : "Niv";
        parts += this.FinalDifficulty == this.GmDifficulty
            ? $" · {word} {this.GmDifficulty}"
            : $" · {word} {this.GmDifficulty} → Diff {this.FinalDifficulty}";
        parts += this.FinalDifficulty <= 0 ? " · réussite automatique" : $" · seuil {this.Threshold}";
        var action = this.Action.Trim();
        return action.Length > 0 ? $"{action} ({parts})" : $"({parts})";
    }
}
