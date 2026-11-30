// Lien vers le plugin en jeu. Colle l'adresse entre les guillemets, par exemple "https://github.com/compte/plugin".
// Tant que la valeur est vide, le lien reste caché partout sur le site.
const PLUGIN_URL = "https://github.com/Rootcaster/AetherGlyph";

document.querySelectorAll("[data-plugin]").forEach(function (el) {
  if (!PLUGIN_URL) return;
  if (el.tagName === "A") el.href = PLUGIN_URL;
  el.hidden = false;
});
