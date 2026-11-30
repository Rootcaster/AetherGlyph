namespace AetherGlyph;

/// <param name="Lines">Le rappel affiché dans la fenêtre.</param>
/// <param name="Chat">La version courte envoyée aux joueurs dans le canal.</param>
public sealed record RuleSection(string Title, string[] Lines, string[] Chat, bool GmOnly = false);

/// <summary>Rappel des règles d'AetherGlyph, édition des Vocations, pour la fenêtre et pour le chat.</summary>
public static class RulesText
{
    /// <summary>Les 46 Vocations rangées par manière de se battre, tirées du catalogue.</summary>
    private static RuleSection VocationsSection()
    {
        var lines = new System.Collections.Generic.List<string>
        {
            "Il y a 46 Vocations, dont 21 correspondent à un job de FF14. La Vocation donne une manière de se battre (Réserve d'attaque et quatre techniques aux Rangs 1, 2, 4 et 6), une capacité signature au Rang 1 et un grand pouvoir au Rang 3, utilisable une fois par scène.",
        };
        for (var m = 0; m < Vocations.Manners.Length; m++)
        {
            var manner = Vocations.Manners[m];
            var list = new System.Collections.Generic.List<string>();
            foreach (var v in Vocations.All)
                if (v.Manner == m) list.Add($"{v.Phrase} ({(v.Job.Length > 0 ? v.Job + " : " : "")}{v.Signature}, {v.Power})");
            lines.Add($"{manner.Name}, attaque en {Rules.PoolNames[manner.Pool]} : {string.Join(" ; ", list)}.");
            lines.Add($"Techniques : {string.Join(" / ", manner.Techniques)}");
        }

        return new RuleSection("Les Vocations", [.. lines],
        [
            "[Règles] Les Vocations : cinq manières de se battre. En première ligne et Au corps à corps attaquent en Puissance, À distance en Célérité, Au chevet des autres et Par l'éther en Éther. Chaque Vocation donne une signature au Rang 1 et un grand pouvoir au Rang 3.",
        ]);
    }

    public static readonly RuleSection[] Sections =
    [
        new("Le jet",
        [
            "Le MJ annonce une Difficulté de 0 à 10. Tu lances un d20 et tu réussis si le résultat atteint le seuil : Difficulté × 3.",
            "Diff 1 : 3 · Diff 2 : 6 · Diff 3 : 9 · Diff 4 : 12 · Diff 5 : 15 · Diff 6 : 18.",
            "Difficulté 0 : pas de jet, réussite automatique.",
            "Difficulté 7 et plus : seuil au-dessus de 20, il faut la baisser avant de lancer.",
            "Seuls les joueurs lancent, le MJ jamais.",
        ],
        [
            "[Règles] Le jet : le MJ annonce une Difficulté, tu lances un d20 et tu réussis si tu atteins Difficulté × 3 (Diff 3 : 9, Diff 4 : 12, Diff 5 : 15, Diff 6 : 18).",
            "[Règles] À Difficulté 0, pas de jet. À 7 et plus, il faut baisser la Difficulté avant de lancer.",
        ]),

        new("Baisser la Difficulté",
        [
            "Chaque cran retire 1 à la Difficulté, donc 3 au seuil. Tout se décide avant le jet.",
            "Compétence entraînée : −1. Spécialisée : −2. Une seule compétence par jet.",
            "Atout (bon outil, aide, terrain) : −1 chacun, 2 par jet.",
            "Effort : −1 par niveau, jusqu'à ton score d'Effort.",
            "Handicap (point faible, blessure, mauvaise posture) : +1 cran.",
            "L'attaque et la défense ne sont pas des compétences : l'entraînement vient seulement des aptitudes.",
        ],
        [
            "[Règles] Baisser la Difficulté, avant le jet : compétence entraînée −1 ou spécialisée −2 (une seule), atout −1 (2 max), Effort −1 par niveau. Un handicap ajoute +1.",
        ]),

        new("Résultats spéciaux",
        [
            "1 : intrusion gratuite du MJ, une complication sans XP en échange.",
            "17 : +1 dégât. 18 : +2 dégâts.",
            "19 : effet mineur, +3 dégâts ou un petit avantage narratif.",
            "20 : effet majeur, +4 dégâts ou un gros avantage narratif ; les points dépensés sont remboursés.",
            "Les bonus de 17 à 20 ne comptent que si le jet réussit.",
        ],
        [
            "[Règles] Résultats spéciaux : 1 = intrusion du MJ. Sur une réussite, 17 = +1 dégât, 18 = +2, 19 = effet mineur (+3), 20 = effet majeur (+4) et points remboursés.",
        ]),

        new("Réserves, Effort, Maîtrise",
        [
            "Trois Réserves : Puissance (force, encaisser, contact), Célérité (agilité, esquive, tir), Éther (magie, savoir, volonté, parole).",
            "Elles baissent quand tu forces un jet, quand tu utilises une aptitude et quand tu prends des dégâts.",
            "Effort : 3 points pour un niveau, 5 pour deux, 7 pour trois, puis +2 par niveau. Maximum : ton score d'Effort.",
            "En combat, un niveau d'Effort peut donner +3 dégâts au lieu d'un cran.",
            "Maîtrise : se retire une fois du coût total de chaque action payée dans cette Réserve.",
        ],
        [
            "[Règles] Effort : dépense 3 points (5 pour deux niveaux, 7 pour trois) de la Réserve du jet pour retirer 1 cran par niveau, ou +3 dégâts en combat. Ta Maîtrise se retire une fois du coût.",
        ]),

        new("Créer son personnage",
        [
            "Un personnage tient en une phrase : « Je suis un·e [Voie] [Tempérament] qui [Vocation]. »",
            "Voie : ta formation d'aventurier (Bretteur, Arcaniste, Éclaireur, Stratège). Elle fixe tes Réserves de départ, ta Maîtrise et ta liste d'aptitudes.",
            "Tempérament : ton caractère, parmi 20, au choix ou au hasard avec /random 20. +2 à une Réserve, une compétence entraînée, un point faible.",
            "Vocation : ce que tu fais d'unique. Elle fixe ta manière de te battre et te donne une capacité à presque chaque Rang.",
            "Finitions : 6 points libres dans tes Réserves, 2 compétences entraînées, une arme, une tenue.",
            "Rang 1 : 2 aptitudes de Voie, la signature et la première technique. Rang 2 : deuxième technique. Rang 3 : 1 aptitude de Voie et le grand pouvoir. Rang 4 : troisième technique. Rang 5 : 1 aptitude de Voie. Rang 6 : technique ultime.",
        ],
        [
            "[Règles] Un personnage tient en une phrase : Je suis un·e [Voie] [Tempérament] qui [Vocation]. La Voie donne les Réserves et les aptitudes, le Tempérament +2 à une Réserve, une compétence et un point faible, la Vocation ta manière de te battre.",
        ]),

        VocationsSection(),

        new("Personnaliser sa Vocation",
        [
            "Reformuler : change les mots, garde les capacités. « qui commande un familier » devient « qui commande un drone de Solution Neuf ». Sur ta fiche, garde la phrase d'origine entre parenthèses.",
            "Composer sur mesure : choisis une manière de se battre, puis la capacité signature et le grand pouvoir de n'importe quelle Vocation, et écris ta phrase.",
            "Limite 1 : Soin renforcé, Soin protecteur et Diagnostic demandent d'avoir Soin, donc la manière « Au chevet des autres ».",
            "Limite 2 : sept grands pouvoirs ne marchent qu'avec leur signature. Curée (Bête dressée), Bouclier de groupe (Compagnon protecteur), Recharge (Charges), Déflagration (Montée en puissance), Frappe assurée (Coup du sort), Crescendo (Aura), Main du destin (Tirage).",
            "Ce qui ne change jamais : le coût, les dégâts, la durée et la limite d'une fois par scène. Tu inventes les mots, pas les chiffres.",
            "Un compagnon n'a ni Réserves ni jet : il agit en plus de ton action, ne peut pas être ciblé et disparaît si tu es À terre.",
            "Un bouclier absorbe les dégâts avant les Réserves et ne se cumule pas avec un autre : on garde le plus fort.",
        ],
        [
            "[Règles] Personnaliser sa Vocation : tu peux la reformuler (les mots changent, pas les capacités) ou la composer sur mesure : une manière de se battre, la signature et le grand pouvoir de n'importe quelle Vocation. Les chiffres ne changent jamais.",
        ]),

        new("Combat",
        [
            "Initiative : jet de Célérité contre le Niveau de l'ennemi le plus dangereux. Ceux qui réussissent jouent un tour gratuit avant tout le monde.",
            "Un tour : les joueurs agissent (une action et un déplacement court), dans l'ordre qu'ils veulent, puis les ennemis attaquent.",
            "Attaquer : jet contre le Niveau de la cible, avec la Réserve de ta Vocation. Réussite : dégâts de l'arme, moins l'Armure de la cible.",
            "Te défendre : jet contre le Niveau de l'attaquant. Célérité pour esquiver, Puissance pour parer, Éther pour résister à un sort.",
            "Défense ratée : ses dégâts, moins ton Armure, retirés de la Puissance, puis de la Célérité, puis de l'Éther.",
            "Armes : légère 2 dégâts (attaque facilitée d'un cran), moyenne 4, lourde 6.",
            "Bouclier : il occupe une main, donc pas d'arme lourde, d'arc ni de catalyseur. Réservé aux Vocations « En première ligne » et « Au corps à corps ». Défenses de Puissance et de Célérité facilitées d'un cran ; il ne protège pas des sorts.",
            "Distances : au contact, proche (un déplacement court), loin (un tour entier).",
        ],
        [
            "[Règles] Combat : les joueurs agissent, puis les ennemis attaquent. Attaque : jet contre le Niveau de la cible avec la Réserve de ta Vocation, dégâts de l'arme moins son Armure.",
            "[Règles] Défense : jet contre le Niveau de l'attaquant (Célérité esquiver, Puissance parer, Éther résister). Raté : ses dégâts moins ton Armure, pris sur Puissance, puis Célérité, puis Éther.",
        ]),

        new("Blessures",
        [
            "En forme : aucune Réserve à 0.",
            "Affaibli : 1 Réserve à 0. L'Effort coûte 1 de plus par niveau ; de 17 à 20, seulement +1 dégât.",
            "À terre : 2 Réserves à 0. Tu ne peux que ramper et parler.",
            "Hors-jeu : 3 Réserves à 0. Tu quittes la scène.",
            "La mort d'un personnage ne se décide jamais aux dés : seulement d'un commun accord entre le joueur et le MJ.",
        ],
        [
            "[Règles] Blessures : 1 Réserve à 0 = Affaibli (Effort +1 par niveau), 2 = À terre (ramper et parler), 3 = Hors-jeu. La mort ne se décide jamais aux dés.",
        ]),

        new("Récupération et Éclats",
        [
            "Récupération : d6 + ton Rang, à répartir entre tes Réserves.",
            "Quatre jets par jour, de plus en plus longs : une action, 10 minutes, 1 heure, une nuit de repos.",
            "Éclats : objets à usage unique, 2 portés au maximum, une action pour en utiliser un.",
            "1 Potion (6 Puissance) · 2 Éther (6 Éther) · 3 Élixir (4 à chaque Réserve) · 4 Queue de phénix (relève un allié) · 5 Cristal de feu (6 dégâts de zone)",
            "6 Cristal de glace (immobilise un tour) · 7 Cristal de vent (Célérité −2 crans) · 8 Cristal de terre (+2 Armure) · 9 Mémoquartz (une question au MJ) · 10 Matéria fêlée (un Effort gratuit)",
        ],
        [
            "[Règles] Récupération : d6 + ton Rang à répartir dans tes Réserves, quatre fois par jour (une action, 10 minutes, 1 heure, une nuit). Éclats : usage unique, 2 portés au maximum.",
        ]),

        new("XP, intrusions, Transcendance",
        [
            "XP : 2 par séance, +1 à +2 pour un objectif majeur, une découverte ou un beau moment de RP.",
            "Dépenser : 1 XP pour relancer un jet et garder le meilleur, 1 XP pour refuser une intrusion, 4 XP pour un progrès.",
            "Un Rang = quatre progrès : Réserves (+4), Maîtrise (+1), Effort (+1), Compétence. Six Rangs.",
            "Intrusion du MJ : une complication proposée à un joueur. Acceptée : 1 XP pour lui et 1 à offrir. Refusée : il paie 1 XP. Sur un 1, elle est gratuite et ne se refuse pas.",
            "Transcendance (optionnel) : jauge de groupe de 3 segments, +1 à chaque 19 ou 20 et à chaque intrusion acceptée. Pleine, un joueur la déclenche : l'effet réussit sans jet.",
            "Selon la Vocation du déclencheur. En première ligne : aucun dégât pour le groupe jusqu'au prochain tour. Au chevet des autres : chacun récupère d6 + Rang et se relève. Les trois autres familles : 12 dégâts à une cible ou 6 à tous, Armure ignorée.",
        ],
        [
            "[Règles] XP : 1 XP pour relancer un jet et garder le meilleur, 1 XP pour refuser une intrusion du MJ, 4 XP pour un progrès. Accepter une intrusion donne 1 XP pour toi et 1 à offrir.",
        ]),

        new("Ennemis et boss (MJ)",
        [
            "Un ennemi de Niveau N se touche au seuil N × 3, inflige N dégâts et a N × 3 PV.",
            "Niv 1 vermine · 2 brigand, gobelin · 3 soldat impérial, loup · 4 centurion, morbol · 5 chimère, mage renégat · 6 béhémoth · 7 dragon adulte, Primordial · 8 Primordial déchaîné.",
            "Boss : PV = Niveau × 2 × nombre de joueurs, dégâts = Niveau + 2.",
            "Chaque tour, en plus de son attaque, une attaque de zone que tous les joueurs doivent défendre.",
            "Meute : quatre ennemis identiques ou plus se jouent comme un seul ennemi d'un Niveau au-dessus.",
            "Boss conseillé : Niveau 5 aux Rangs 1 et 2, Niveau 6 aux Rangs 3 et 4, Niveau 7 aux Rangs 5 et 6.",
            "Le Niveau est une falaise : pour un combat plus dur, ajoute des sbires ou des PV plutôt qu'un Niveau.",
            "À 3 joueurs, le format tendu est le boss accompagné de 2 sbires de Niveau 3.",
            "Repères de rôle : les Vocations « En première ligne » jouent le tank, celles « Au chevet des autres » le soigneur, les trois autres familles les DPS.",
            "Valider une Vocation : une seule par personnage. Une reformulation ne change que les mots. Une Vocation sur mesure respecte les deux limites. Un effet inventé doit se ramener à une capacité existante.",
            "Changer de Vocation est possible entre deux séances, avec l'accord du MJ.",
        ],
        [],
        true),
    ];
}
