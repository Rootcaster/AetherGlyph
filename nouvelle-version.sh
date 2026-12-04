#!/usr/bin/env bash
# Prépare une nouvelle version du plugin : met le numéro dans le projet et dans repo.json,
# compile, et indique où se trouve l'archive à publier.
#
#   ./nouvelle-version.sh 0.6.0.0
#
# Ne met rien en ligne : la publication (commit, tag, Release) reste à faire ensuite.
set -euo pipefail
cd "$(dirname "$0")"

version="${1:-}"
if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
  echo "Usage : $0 X.Y.Z.W   (quatre nombres, par exemple 0.6.0.0)" >&2
  exit 1
fi

sed -i "s#<Version>[^<]*</Version>#<Version>${version}</Version>#" AetherGlyph.csproj

python3 - "$version" <<'PY'
import json, sys, time
version = sys.argv[1]
with open("repo.json", encoding="utf-8") as f:
    depot = json.load(f)
for plugin in depot:
    if plugin.get("InternalName") == "AetherGlyph":
        plugin["AssemblyVersion"] = version
        plugin["LastUpdate"] = int(time.time())
with open("repo.json", "w", encoding="utf-8") as f:
    json.dump(depot, f, ensure_ascii=False, indent=2)
    f.write("\n")
PY

dotnet build -c Release --nologo -v quiet

zip="bin/Release/AetherGlyph/latest.zip"
construit=$(python3 -c "import json,zipfile,sys; print(json.loads(zipfile.ZipFile(sys.argv[1]).read('AetherGlyph.json'))['AssemblyVersion'])" "$zip")
if [[ "$construit" != "$version" ]]; then
  echo "Attention : l'archive contient la version $construit au lieu de $version." >&2
  exit 1
fi

if grep -q "TON_PSEUDO" repo.json AetherGlyph.json; then
  echo "Rappel : remplace TON_PSEUDO par ton pseudo GitHub dans repo.json et AetherGlyph.json."
fi

echo
echo "Version $version prête."
echo "Archive à publier : $(pwd)/$zip"
echo "Ensuite : git add -A && git commit -m \"Version $version\" && git tag v$version && git push --follow-tags"
