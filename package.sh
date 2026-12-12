#!/bin/zsh
# Builds everything a release needs into dist/:
#   TheSquad/           the mod folder players install, and the Steam Workshop upload's content
#   TheSquad.zip        that folder zipped, for a GitHub release
#   workshop_item.vdf   the Workshop upload config, with this checkout's paths filled in
set -euo pipefail
cd "$(dirname "$0")"
DOTNET_ROOT="$HOME/.dotnet" "$HOME/.dotnet/dotnet" build -c Release --nologo -v quiet
rm -rf dist
mkdir -p dist/TheSquad
cp bin/Release/net9.0/TheSquad.dll mod_manifest.json dist/TheSquad/
(cd dist && zip -q -r TheSquad.zip TheSquad)
sed "s|\${REPO}|$PWD|g" workshop_item.template.vdf > dist/workshop_item.vdf
echo "Packaged dist/TheSquad"
