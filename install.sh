#!/bin/zsh
# Packages the mod and copies it into the game's mods folder (macOS Steam install).
set -euo pipefail
cd "$(dirname "$0")"
MODS_DIR="$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods"
./package.sh
mkdir -p "$MODS_DIR/TheSquad"
cp dist/TheSquad/* "$MODS_DIR/TheSquad/"
echo "Installed to $MODS_DIR/TheSquad"
