# AetherGlyph — plugin Dalamud

<img src="images/icon.png" width="96" alt="Icône d'AetherGlyph : un cristal d'éther dans un dé à vingt faces">

Le JDR **AetherGlyph** dans FINAL FANTASY XIV : fiche de personnage, jets annoncés
dans le chat et outils du MJ. Création de fan gratuite et non officielle, par RootCaster.

Le site du jeu : **https://rootcaster.github.io/AetherGlyph/** (livre de règles, créateur de
personnage, kit Discord).

## Installer

1. En jeu, tape `/xlsettings` et ouvre l'onglet **Expérimental**.
2. Dans « Dépôts de plugins personnalisés », colle ce lien, clique sur **+** puis enregistre :

   ```
   https://raw.githubusercontent.com/Rootcaster/DalamudPlugins/main/repo.json
   ```

3. Tape `/xlplugins`, cherche « AetherGlyph » et installe-le.
4. Ouvre-le avec `/aetherglyph` (ou `/aeg`).

Les mises à jour arrivent ensuite toutes seules.

Ce lien est le [dépôt commun](https://github.com/Rootcaster/DalamudPlugins) à tous les plugins de
RootCaster. L'ancien lien, propre à AetherGlyph, continue de fonctionner : si tu l'as déjà ajouté,
tu n'as rien à changer.

### Numérotation des versions

Le plugin est numéroté en `0.x` tant qu'il n'a pas été éprouvé en vraie partie : la `1.0` viendra
après. Les toutes premières versions avaient été publiées sous les numéros `1.0.0.0` et `1.0.0.1`.
Si tu avais installé l'une d'elles, désinstalle le plugin puis réinstalle-le une fois : Dalamud ne
propose pas de mise à jour vers un numéro plus petit. Ta fiche et tes réglages restent en place, tant que tu ne demandes pas à Dalamud de supprimer les
données du plugin.

## Ce qu'il fait

À l'ouverture, tu choisis **Joueur** ou **Maître du jeu**.

**Joueur**
- Fiche de personnage : Voie, Tempérament, Vocation (46 du livre ou sur mesure), Réserves,
  compétences, facilités à cocher.
- Jets d'action, d'attaque et de défense : Difficulté annoncée par le MJ, compétence, atouts,
  Effort, handicaps. Le coût est déduit des Réserves et le résultat annoncé dans le canal choisi.
- Code de fiche à envoyer au MJ, et import d'un code.

**Maître du jeu**
- Scène : description, puis jet demandé avec la Difficulté et la caractéristique visée.
- Combat : PNJ (PV, Armure, pouvoirs spéciaux, annonces d'attaque) et ordre d'initiative.
- Fiches des joueurs, mises à jour depuis les résultats lus dans le chat.
- Notes et rappel des règles à envoyer aux joueurs.

Le plugin écrit dans le chat à ta place, uniquement quand tu cliques sur un bouton. En /dire,
il affiche un avertissement et demande une confirmation avant chaque envoi.

## Tout en local

- **Aucun compte, aucun serveur, aucune inscription.** Le plugin ne se connecte à rien.
- Tes fiches, tes notes et tes réglages restent dans le dossier de configuration de Dalamud,
  sur ton ordinateur.
- Pour que le MJ voie une fiche, le joueur clique « Copier le code de ma fiche » et lui envoie
  ce code lui-même, par message privé par exemple. Le MJ le colle dans son onglet Joueurs.
- Ensuite, le suivi des Réserves passe uniquement par ce que chacun écrit dans le chat du jeu.

La seule chose qui quitte ton ordinateur, ce sont les messages que tu envoies dans le chat en
cliquant sur un bouton, et le code de fiche que tu choisis de donner à ton MJ.

## Compiler

Il faut le SDK .NET 10 et une installation de Dalamud (XIVLauncher).

```bash
dotnet build -c Release
```

L'archive à distribuer est `bin/Release/AetherGlyph/latest.zip`.

## Publier une version

```bash
./nouvelle-version.sh 0.6.0.0
```

Le script met le numéro dans le projet et dans `repo.json`, puis compile. Il reste à pousser
le commit et l'étiquette `v0.6.0.0` : l'action GitHub crée alors la Release avec `latest.zip`.
C'est le numéro dans `repo.json` qui déclenche la mise à jour chez les joueurs. Le dépôt commun, lui,
reprend la nouvelle Release tout seul dans l'heure.

## Conçu avec Claude

Par souci de transparence : le code de ce plugin a été écrit par
[Claude](https://claude.com/claude-code), l'assistant d'Anthropic, avec Claude Code. RootCaster a
conçu le jeu AetherGlyph, décidé de ce que le plugin devait faire, orienté le travail et fait les
essais en jeu.

Claude apparaît pour cette raison parmi les contributeurs du dépôt.

## Licence

Copyright © 2026 RootCaster. Le code du plugin est distribué sous [licence MIT](LICENSE) : tu peux
le réutiliser et le modifier librement, à condition de conserver l'avis de copyright.

La licence MIT couvre le code. Les règles du jeu et les textes adaptés du Cypher System restent
soumis à la Cypher System Open License rappelée ci-dessous.

## Mentions

Compatible with the Cypher System. This product is an independent production and is not
affiliated with Monte Cook Games, LLC. It is published under the Cypher System Open License,
found at http://csol.montecookgames.com. CYPHER SYSTEM and its logo are trademarks of
Monte Cook Games, LLC in the U.S.A. and other countries.

Ce plugin n'a aucun lien avec Square Enix et n'est ni approuvé ni soutenu par elle.
FINAL FANTASY XIV © SQUARE ENIX.
