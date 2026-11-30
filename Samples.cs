using System.Collections.Generic;

namespace AetherGlyph;

/// <summary>Trois fiches de test complètes, bâties sur les trois exemples du chapitre 6.</summary>
public static class Samples
{
    public static List<Character> Create() => [Technomancienne(), ChevalierApothicaire(), ChasseuseDePrimes()];

    /// <summary>Rang 3 : Effort 3, Maîtrise 2, compétence spécialisée, pouvoir disponible.</summary>
    private static Character Technomancienne() => new()
    {
        Name = "[Test] Mirelle Tissefer",
        Descriptor = "Ingénieuse",
        Type = "Arcaniste",
        Concept = "commande un drone de Solution Neuf",
        VocationOrigin = "qui commande un familier",
        Peuple = "Hyuroise",
        Rank = 3,
        Xp = 2,
        Poste = "Par l'éther",
        // Arcaniste 7/9/12, +2 Éther (Ingénieuse), +6 libres (2/2/2), +8 de progrès (3/2/3)
        Max = [12, 13, 19],
        Cur = [12, 13, 15],
        Edge = [0, 1, 2],
        Effort = 3,
        Weapon = "Catalyseur magitek (moyenne)",
        WeaponDamage = 4,
        Armor = 1,
        Skills =
        [
            new Skill { Name = "Mécanique", Level = 2 },
            new Skill { Name = "Érudition", Level = 1 },
            new Skill { Name = "Perception", Level = 1 },
            new Skill { Name = "Éthérologie", Level = 1 },
        ],
        Modifiers =
        [
            new Modifier { Name = "Maîtrise des sorts", Kind = 0, Mode = 2, Steps = 1 },
            new Modifier { Name = "Sort perçant (ignore l'Armure)", Kind = 2, Mode = 2, Steps = 0, Cost = 1 },
            new Modifier { Name = "Affinité foudre", Kind = 2, Mode = 2, Steps = 0, Damage = 1 },
            new Modifier { Name = "Incantation posée", Kind = 2, Mode = 2, Steps = 0, Damage = 3 },
            new Modifier { Name = "Drone, forme offensive", Kind = 2, Mode = 2, Steps = 0, Damage = 2 },
            new Modifier { Name = "Trousse d'outils magitek", Kind = 1, Mode = 1, Steps = 1 },
            new Modifier { Name = "Lunettes d'analyse éthérique", Kind = 1, Mode = 1, Steps = 1 },
        ],
        Weakness = "Intimidation",
        TypeAbilities = "Maîtrise des sorts : entraînée à l'attaque avec les sorts.\nSort perçant (1 Éther) : le sort ignore l'Armure de la cible.\nBarrière (2 Éther) : +1 Armure jusqu'à la fin de la scène.",
        PosteAbilities = "Affinité : mes sorts de foudre font +1 dégât.\nIncantation posée : mes sorts font +3 dégâts à chaque tour où je ne me déplace pas.",
        TraitCatalog = "Compagnon à formes",
        TraitName = "Drone à modules",
        TraitDesc = "Un drone qui change de module à chaque tour : canon (+2 dégâts), champ de force (bouclier de 2) ou tir en arc (seconde cible, 2 dégâts).",
        PowerCatalog = "Frappe de zone",
        PowerName = "Frappe orbitale",
        PowerDesc = "Le drone désigne la zone et le ciel répond : 3 dégâts automatiques à tous les ennemis, en plus de mon action.",
        Eclat1 = "Éther (rend 6 points d'Éther)",
        Eclat2 = "Cristal de vent (action de Célérité facilitée de 2 crans)",
        Progress = [true, false, false, false],
        Notes = "Fiche de test. Bonne pour essayer l'Effort à plusieurs niveaux et la compétence spécialisée.",
    };

    /// <summary>Rang 1 : la fiche de départ la plus simple, tenue lourde.</summary>
    private static Character ChevalierApothicaire() => new()
    {
        Name = "[Test] Aldric Valfiole",
        Descriptor = "Honorable",
        Type = "Bretteur",
        Concept = "soigne avec ses fioles",
        VocationOrigin = Vocations.Custom,
        Peuple = "Élézen",
        Rank = 1,
        Xp = 3,
        Poste = "En première ligne",
        // Bretteur 11/10/7, +2 Puissance (Honorable), +6 libres (2/2/2)
        Max = [15, 12, 9],
        Cur = [15, 12, 9],
        Edge = [1, 0, 0],
        Effort = 1,
        Weapon = "Épée longue (moyenne)",
        WeaponDamage = 4,
        Armor = 3,
        Skills =
        [
            new Skill { Name = "Résister à la peur", Level = 1 },
            new Skill { Name = "Médecine", Level = 1 },
            new Skill { Name = "Alchimie", Level = 1 },
        ],
        Modifiers =
        [
            new Modifier { Name = "Garde", Kind = 0, Mode = 3, Steps = 1 },
            new Modifier { Name = "Frappe brutale", Kind = 2, Mode = 2, Steps = 0, Damage = 2, Cost = 1 },
            new Modifier { Name = "Bouclier levé", Kind = 1, Mode = 3, Steps = 1 },
            new Modifier { Name = "Trousse d'apothicaire", Kind = 1, Mode = 1, Steps = 1 },
        ],
        Weakness = "Tromperie",
        TypeAbilities = "Garde : entraîné en défense de Puissance.\nFrappe brutale (1 Puissance) : +2 dégâts sur une attaque au contact.",
        PosteAbilities = "Provocation (1 Puissance) : un ennemi doit m'attaquer à son prochain tour. Ne prend pas mon action.",
        TraitCatalog = "Tirage",
        TraitName = "Fiole au hasard",
        TraitDesc = "Une fiole attrapée au hasard dans la sacoche et lancée à un allié : /random 3 gratuit à chaque tour.",
        PowerCatalog = "Grand soin",
        PowerName = "Élixir de réserve",
        PowerDesc = "La fiole gardée pour les mauvais jours : rend 8 points à un allié, sans jet. Disponible au Rang 3.",
        Eclat1 = "Potion (rend 6 points de Puissance)",
        Notes = "Fiche de test. Vocation sur mesure (En première ligne + Tirage + Grand soin). Personnage de départ : Effort 1, une seule Maîtrise.",
    };

    /// <summary>Rang 2, Puissance à 0 : permet de tester l'état Affaibli et une récupération déjà utilisée.</summary>
    private static Character ChasseuseDePrimes() => new()
    {
        Name = "[Test] Kaelys Ombrevent",
        Descriptor = "Méfiante",
        Type = "Éclaireur",
        Concept = "traque ses cibles pour la prime",
        VocationOrigin = Vocations.Custom,
        Peuple = "Miqo'te",
        Rank = 2,
        Xp = 5,
        Poste = "À distance",
        // Éclaireur 9/11/8, +2 Célérité (Méfiante), +6 libres (2/2/2), +4 de progrès (1/2/1)
        Max = [12, 17, 11],
        Cur = [0, 9, 11],
        Edge = [0, 2, 0],
        Effort = 2,
        Weapon = "Arc long (moyenne)",
        WeaponDamage = 4,
        Armor = 2,
        Skills =
        [
            new Skill { Name = "Perception", Level = 2 },
            new Skill { Name = "Survie", Level = 1 },
            new Skill { Name = "Discrétion", Level = 1 },
            new Skill { Name = "Pistage", Level = 1 },
        ],
        Modifiers =
        [
            new Modifier { Name = "Coup précis", Kind = 2, Mode = 2, Steps = 1, Cost = 1 },
            new Modifier { Name = "Harcèlement (cible engagée au contact)", Kind = 2, Mode = 2, Steps = 1 },
            new Modifier { Name = "Tir dans le dos (Opportuniste)", Kind = 2, Mode = 2, Steps = 0, Damage = 2 },
            new Modifier { Name = "Position en hauteur", Kind = 1, Mode = 2, Steps = 1 },
            new Modifier { Name = "Matériel de pistage", Kind = 1, Mode = 1, Steps = 1 },
        ],
        Weakness = "Persuasion",
        TypeAbilities = "Sens du terrain : entraînée en Perception et en Survie.\nCoup précis (1 Célérité) : attaque facilitée d'un cran.",
        PosteAbilities = "Harcèlement : attaque facilitée d'un cran contre un ennemi engagé au contact.\nSoutien (2 Célérité) : un allié fait +2 dégâts jusqu'à mon prochain tour. Ne prend pas mon action.",
        TraitCatalog = "Opportuniste",
        TraitName = "Tir dans le dos",
        TraitDesc = "Une flèche dans le dos d'une cible distraite : +2 dégâts contre un ennemi occupé par un autre que moi.",
        PowerCatalog = "Ouverture",
        PowerName = "Fusée éclairante",
        PowerDesc = "Une fusée qui expose l'ennemi : la prochaine attaque de chaque allié est facilitée d'un cran. Disponible au Rang 3.",
        Eclat1 = "Cristal de glace (immobilise une cible un tour)",
        Eclat2 = "Queue de phénix (relève un allié)",
        Recoveries = [true, false, false, false],
        Progress = [true, true, false, false],
        Notes = "Fiche de test. Puissance à 0 : état Affaibli (Effort +1 par niveau, 17 à 20 = +1 dégât seulement).",
    };
}
