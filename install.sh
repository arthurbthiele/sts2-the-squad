#!/bin/zsh
# Packages the mod and copies it into the game's mods folder (macOS Steam install).
set -euo pipefail
cd "$(dirname "$0")"
# The game reads the mod's DLL from disk lazily, so replacing it under a running game makes type names come back
# as garbage (KeyNotFoundException for ids like CHARACTER.Y_ADD), which breaks the end of a run.
if pgrep -f "SlayTheSpire2.app/Contents/MacOS" >/dev/null; then
  echo "Slay the Spire 2 is running. Quit it before installing." >&2
  exit 1
fi
MODS_DIR="$HOME/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods"
./package.sh
mkdir -p "$MODS_DIR/TheSquad"
cp dist/TheSquad/* "$MODS_DIR/TheSquad/"
echo "Installed to $MODS_DIR/TheSquad"
