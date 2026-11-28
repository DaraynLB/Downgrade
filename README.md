# Downgrade

A RimWorld mod that adds a **Reroll gear** button to pawns. You pick an era, and everything the pawn carries above it is replaced with gear from that era, **paid for with the value of what was taken away**.

It was requested by a player of era-themed scenarios (neolithic, medieval, industrial runs) whose themes kept breaking: V.O.I.D. elites arriving with ultra-tech guns and dozens of implants, the Horax cult with Spacer gear. Faction and research limits don't catch these pawns, because they come from hidden factions, scripted events and custom gear lists. Downgrade keeps them numerous and dangerous, but on equal footing with the colony's era.

Supports RimWorld **1.6 and 1.7**. Requires [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077).

## What it does

Select one pawn or a whole raid, click **Reroll gear**, and pick Neolithic, Medieval, Industrial, Spacer or Ultra.

- **Only gear above the era is replaced.** An item is above it if the item or its material is from a later era, so a hyperweave jacket is Spacer gear.
- **Weapons** become an era weapon of the same kind (ranged or melee). **Apparel** is replaced slot for slot with era apparel the pawn's body can wear, modded bodies included. **Implants** become the era's version of that body part (a peg leg, a wooden hand) or a natural part. **Combat drugs** above the era are taken out of the inventory, along with their active effects. Addictions stay.
- **The budget is the value of what was taken,** kept separately for weapons, apparel and implants. It buys the best era gear it can, then raises that gear's quality (up to Masterwork, or Excellent with Itemization Overhaul), then buys combat traits from a whitelist. The rest is discarded.
- **Fair to reroll again:** the budget is recorded at a pawn's first reroll, and traits a reroll added are removed on the next one.
- **No loot:** replaced items are destroyed, not dropped.
- **Implants and drugs are optional:** two settings, both on by default, let players leave every pawn's implants, or its combat drugs and their effects, alone. Kept implants add nothing to the budget.
- Hostile pawns get the button by default. Visitors, traders, prisoners and colonists can be turned on in the settings, and rerolling your own colonists or prisoners always asks first.

Every setting is explained in the [player's guide to the settings](docs/settings-guide.md).

## What it does not touch

- Raid size, raid frequency, raid points and faction behavior
- What traders sell
- The player's research or tech level
- Animals, mechanoids, Anomaly entities and mod monsters (they never get the button)
- Skills, levels, and any trait Downgrade didn't add

## Compatibility

Combat Extended (ammo swaps with the gun), Itemization Overhaul (quality tiers, relics, jewelry, Apex champions), [RH2] Faction: V.O.I.D., Elite Raid Plus, Isekai RPG Leveling with its Guild and Creatures add-ons, and Big and Small are supported, with no hard dependency on any of them. The [Workshop description](docs/steam-workshop-description.txt) lists what was tested on which game version, and what wasn't.

## Building from source

Requires the .NET 10 SDK and the .NET Framework 4.7.2 Developer Pack.

```
cd Source
dotnet build
```

One build produces `1.6/Assemblies/Downgrade.dll` (net472, RimWorld 1.6) and `1.7/Assemblies/Downgrade.dll` (net10.0, RimWorld 1.7). `LoadFolders.xml` loads the right one for each game version. The build then copies the runtime files (`About/`, `LoadFolders.xml`, `1.6/`, `1.7/`, `Defs/`, `Languages/`, `Patches/`, `Textures/`) into RimWorld's `Mods/Downgrade` folder. The default path is the Steam install. Override it with `-p:RimWorldModsPath=...`.

The game references come from the `Krafs.Rimworld.Ref` NuGet package, and Harmony from `Lib.Harmony`. Harmony is compile-time only: the Harmony mod supplies the runtime DLL.

## Folder layout

| Folder | What's in it | Published |
|---|---|---|
| `About/` | `About.xml` and the Workshop preview image | yes |
| `1.6/`, `1.7/` | The built DLL for each game version | yes |
| `Defs/` | Material eras, the starter trait whitelist, what counts as a combat effect, and balance constants | yes |
| `Languages/` | Every player-facing string (English) | yes |
| `Patches/` | Compatibility patches (Itemization Overhaul bosses, Isekai Guild placeholder) | yes |
| `Textures/` | The Reroll gear button icon | yes |
| `Source/` | The C# project | no |
| `Art/` | Source artwork and `make_images.py`, which builds `About/Preview.png` | no |
| `docs/` | The [PRD](docs/PRD.md), the [settings guide](docs/settings-guide.md), the Workshop description and dated progress updates | no |
| `specs/` | The [feature spec](specs/001-pawn-gear-reroll/spec.md), plan, tasks and in-game test records | no |

Other mods can add their materials to an era, or mark a pawn kind as an exempt boss, with ordinary XML patches. See [the mod extension contract](specs/001-pawn-gear-reroll/contracts/mod-extension-contract.md).

## Installing

Subscribe on the Steam Workshop, or build from source as above. In RimSort, enable **Harmony** first, then **Downgrade**.

## Credits

Built with the help of Claude (Anthropic).
