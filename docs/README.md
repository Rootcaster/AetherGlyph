# Site AetherGlyph

Ce dossier `docs/` est le site statique d'AetherGlyph : page d'accueil, livre de règles, Forge des Archétypes et kit Discord.
Il est servi par GitHub Pages depuis le dépôt du plugin. Aucune base de données, aucun serveur.

## Mise en ligne

1. Copie ce dossier `docs/` à la racine du dépôt `Rootcaster/AetherGlyph`, à côté du code du plugin.
2. Envoie-le :

   ```bash
   git add docs
   git commit -m "Ajout du site"
   git push
   ```

3. Sur GitHub : **Settings**, puis **Pages**. Source **Deploy from a branch**, branche par défaut du dépôt, dossier **/docs**, puis **Save**.
4. Une à deux minutes plus tard, le site est à l'adresse `https://rootcaster.github.io/AetherGlyph/`.

Le dépôt doit être **public** : l'offre gratuite de GitHub ne publie pas de site depuis un dépôt privé.

## Contenu

| Fichier | Rôle |
| --- | --- |
| `index.html` | Page d'accueil |
| `regles.html` | Livre de règles illustré, avec recherche |
| `forge.html` | Forge des Archétypes, le créateur de personnage |
| `discord.html` | Kit Discord : les règles découpées en posts de forum |
| `404.html` | Page affichée pour un lien cassé |
| `assets/site.js` | Adresse du plugin, utilisée par le menu et la carte de l'accueil |
| `assets/fonts.css`, `assets/fonts/` | Polices hébergées avec le site |
| `.nojekyll` | Demande à GitHub de servir les fichiers sans les transformer |

## Nom de domaine (facultatif)

Fais les étapes dans cet ordre : GitHub d'abord, le DNS ensuite.

1. Dans **Settings > Pages**, sous « Custom domain », saisis ton domaine et **Save**.
   GitHub ajoute un fichier `CNAME` dans `docs/` : récupère-le avec `git pull` avant ton prochain envoi.
2. Chez ton vendeur de nom de domaine :

   | Pour | Type | Nom | Valeur |
   | --- | --- | --- | --- |
   | `www.exemple.org` | CNAME | `www` | `rootcaster.github.io` |
   | `exemple.org` | A | `@` | `185.199.108.153` |
   | | A | `@` | `185.199.109.153` |
   | | A | `@` | `185.199.110.153` |
   | | A | `@` | `185.199.111.153` |

   Configure les deux (avec et sans `www`), supprime les enregistrements par défaut du vendeur, et n'ajoute pas d'enregistrement générique `*`.
3. Coche **Enforce HTTPS** dès que la case devient disponible. Compte jusqu'à 24 heures.

Valeurs tirées de la documentation de GitHub, consultée le 30 novembre 2026 :
https://docs.github.com/en/pages/configuring-a-custom-domain-for-your-github-pages-site/managing-a-custom-domain-for-your-github-pages-site

## Licences

- Règles : création de fan gratuite, compatible avec le Cypher System, publiée sous la Cypher System Open License. Mentions complètes sur la page d'accueil et à la fin du livre de règles.
- FINAL FANTASY XIV © SQUARE ENIX. Ce site n'a aucun lien avec Square Enix.
- Polices Marcellus, Source Serif 4 et IBM Plex Mono : SIL Open Font License 1.1, texte dans `assets/fonts/LICENCES.txt`.
