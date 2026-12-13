# The Squad

A Slay the Spire 2 mod that adds one new character: all of the others at once.

![The Squad on the character select screen](preview.jpg)

- **443 max HP**: everyone's health added together.
- **A 62-card starting deck**: every character's starting deck, shuffled into one.
- **All six starting relics.**
- **Card rewards, relics and potions from every character's pool.**
- Orb slots, an arrow slot and the star counter, so everyone's cards work.

In combat the whole squad stands in a huddle, and they all attack, cast and get hit together.

![The Squad in combat](combat.jpg)

It is not balanced. The deck is enormous and unfocused, and the health pool mostly makes up for it.

## Installing

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3855276832), or install by hand:

1. Download `TheSquad.zip` from the releases page and unzip it.
2. Put the `TheSquad` folder in a `mods` folder next to the game's executable.
   - Windows: `Slay the Spire 2\mods\TheSquad`
   - macOS: `SlayTheSpire2.app/Contents/MacOS/mods/TheSquad`
3. Start the game. The Squad is on the character select screen, already unlocked.

## Things to know

- **Modded saves are separate.** The game keeps a separate profile for modded play, so your normal progress isn't touched.
- **Ascension starts at 0**, as for any new character. To skip ahead, open the game's console and run `unlock ascensions`.
- **Multiplayer is untested.** Everyone in the run would need the mod.
- **Finish runs before removing the mod.** A saved run as the Squad can't be continued without it.
- **Game updates may break it.** It was built against game version 0.115.0.

## How it works

The Squad reads everything from the game's own characters when the game starts: health, decks, relics and card pools. If a base-game character's starting deck changes in an update, the Squad's changes with it, and a new base-game character would be added to the squad automatically.

It ships no art. The huddle, the striped portraits and the striped background are put together while the game runs from the art the game already has.

It has no dependencies. [BaseLib](https://github.com/Alchyr/BaseLib-StS2) was the reference for which parts of the game need patching to support a custom character.

## Building

You need the .NET 9 SDK and a copy of the game.

```
dotnet build -c Release -p:Sts2DataDir="<folder containing sts2.dll>"
```

On a Mac with the SDK in `~/.dotnet` and the game in the default Steam location, `./install.sh` builds the mod and copies it into the game.

## Licence

MIT. See [LICENSE](LICENSE). Slay the Spire 2 and its art belong to Mega Crit; this mod includes none of it apart from the two screenshots above.
