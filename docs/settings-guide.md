# Downgrade — Player's Guide to the Settings

Everything you can change in this mod is in one settings window, with no files to edit. This guide explains what each setting does, with examples from real test games.

You can't break anything by experimenting. Every change applies straight away, without a reload or a restart, and **Reset all to defaults** at the bottom of the window puts everything back. Settings are saved when you close the window.

## Where to find it

In RimWorld's main menu or in a running game: **Options → Mod Settings → Downgrade**.

Each section has an ⓘ icon next to its title. Hover over it for a short explanation. Most options also have a tooltip of their own.

## The idea in one paragraph

Some factions show up with gear far beyond your colony's era: a V.O.I.D. elite with an ultra-tech gun and fifty implants, or a mercenary with a sniper rifle in your medieval run. Downgrade adds a **Reroll gear** button to those pawns. You pick an era, and everything they carry above it is replaced with gear from that era, **paid for with the value of what was taken away**. A rich pawn stays dangerous, just in an era-appropriate way: better quality, better armor, maybe a combat trait. Nothing is dropped, so rerolling never gives you free loot.

## Using the Reroll gear button

Select one or more pawns and click **Reroll gear** in the command bar at the bottom of the screen. A menu offers **Neolithic**, **Medieval**, **Industrial**, **Spacer** and **Ultra**. Your last pick is marked "(last used)", and the game remembers it between sessions.

- **Several pawns at once:** select a whole raid and click once. Everyone selected is rerolled to the same era. Pawns that can't have the button, such as animals and mechanoids, are skipped and counted in the message ("Rerolled 20 pawn(s) to Neolithic. 3 skipped.").
- **Nothing to do:** if a pawn has nothing above the era, it's left alone and the message says so ("Trabe has no gear above Medieval.").
- **Your own people:** rerolling a colonist or a prisoner always asks first, because their old gear is destroyed and that can't be undone.
- **Rerolling again is fair.** The budget is worked out once, at a pawn's first reroll, and every later reroll starts again from that same budget. Traits a reroll added are taken away on the next one. So you can reroll the same pawn as often as you like: it never gets steadily weaker, and it never piles up traits.

What counts as "above the era": an item is above it if the item itself **or** its material is from a later era. A jacket is Medieval, but a hyperweave jacket is Spacer gear, so a Medieval reroll replaces it.

What happens to each kind of gear:

| Gear | What a reroll does |
|---|---|
| Weapons | Replaced with an era weapon of the same kind: ranged stays ranged, melee stays melee. A weapon carried in the inventory is replaced too, and its replacement goes back into the inventory. Grenades and one-shot launchers are removed when above the era but never handed out. |
| Armor and clothing | Replaced slot for slot with era apparel the pawn's body can actually wear, including modded bodies such as Big and Small's giants and lamias. If nothing from the era fits a slot, the slot is left empty. |
| Implants and bionics | Each becomes the best era part the budget allows for that body part (peg legs, wooden feet and wooden hands in Neolithic and Medieval), or a natural body part when the era has none. A brain implant such as a painstopper is simply removed. A hostile mechanitor keeps its mechlink. You can turn this off under **What gets rerolled**. |
| Drugs | Combat drugs above the era are taken out of the inventory, and their active effects (such as a go-juice high) are removed. Addictions stay. See **Combat drugs** below. You can turn this off under **What gets rerolled**. |
| Everything else | Left alone: food, medicine, silver, and drugs that don't help in a fight. |

An example from testing: a mercenary sniper rerolled to Medieval lost a sniper rifle, a gas mask and a flak vest, and got a recurve bow and a ceremonial cultist mask. Nothing medieval fit the vest's slot under the parka the sniper kept, so that slot stayed empty.

## Who can be rerolled

Choose which pawns get the Reroll gear button. Each pawn belongs to the first group that fits: your colonists, your prisoners, anyone hostile to you, trade caravan members, then everyone else (visitors).

Pawns that can't carry gear never get the button, whatever you tick here: animals, mechanoids, Anomaly entities, and monsters from mods such as Isekai Creatures.

### Hostile pawns

**Default:** on.

Raiders and anyone else hostile to your colony get the button.

### Visitors

**Default:** off.

Friendly or neutral visitors who aren't traders get the button.

### Traders

**Default:** off.

Everyone in a trade caravan gets the button: the trader and the caravan's guards. Their trade stock is never changed.

### Prisoners

**Default:** off.

Your prisoners get the button. Rerolling them asks for confirmation first.

### Colonists

**Default:** off.

Your own colonists get the button. Rerolling them asks for confirmation first.

### Allow named bosses and heroes

**Default:** off.

Named bosses from other mods, such as Itemization Overhaul's Apex champions, never get the button unless this is on. Even with it on, a boss still needs its group ticked above. For example, an Apex champion arrives without a faction, so it counts as a visitor.

## What gets rerolled

Choose what a reroll may change. These two options apply to every pawn. Weapons and apparel above the era are always replaced.

Turn one off to keep pawns as tough as they arrived. A V.O.I.D. elite with implants off still trades its ultra-tech gun and power armor for medieval gear, but keeps all fifty of its implants.

### Reroll implants and bionics

**Default:** on.

When on, implants and bionics above the era become the era's version of that body part, or a natural one (see the table above). When off, every pawn keeps all its implants.

Implants a pawn keeps add nothing to its budget, so a heavily augmented pawn gets fewer traits. In testing, a V.O.I.D. elite's implants were worth about 664,000 silver. With implants off, its traits came only from what its gun and armor were worth.

Turning this off never loses anything. Downgrade keeps the implant budget it recorded for the pawn, and once you turn the option back on, the next reroll spends it again. That works whether the pawn's first reroll had implants on or off.

While this is off, **Reroll bionics added by Elite Raid Plus** is greyed out, because every pawn keeps its implants anyway.

### Remove combat drugs and their effects

**Default:** on.

When on, combat drugs above the era are taken out of the inventory, and their active effects, such as a go-juice high, are removed. When off, every pawn keeps both: a raider with go-juice and yayo in its pack and a go-juice high keeps all three. Addictions always stay, either way.

While this is off, the **Combat drugs** list is greyed out and can't be changed. Your choices in it are kept for when you turn this back on.

## Leftover budget

When a pawn is rerolled, the value of its above-era gear becomes its budget. Weapons, apparel and implants each have their own budget. The value used is the item's base value, before any quality or rarity markup. The budget is spent in this order:

1. **Gear.** Each replaced item gets a share of its category's budget, in proportion to its value. The reroll picks at random among the era items that share can buy, favoring the more expensive ones: anything costing at least half as much as the priciest affordable item is in the running. Money a slot doesn't spend carries over to the next slot.
2. **Quality.** What's left in each category raises the quality of the new gear in that category, one step at a time, cheapest step first, up to the **Highest quality bought** cap.
3. **Traits.** What's left of all three budgets is pooled and buys traits from the **Trait whitelist**, up to **Max traits added**.
4. **The rest is discarded.**

Two pawns rerolled to Medieval in testing show how it plays out:

| Pawn | Budget | Got |
|---|---|---|
| Scavenger whose only above-era item was its gun | weapon 255, apparel 0 | a normal-quality crossbow, no traits |
| Mercenary elite with a better gun and armor | weapon 355, apparel 450 | a good-quality crossbow, masterwork pants, and the Fast walker trait (200) |

### Highest quality bought

**Choices:** Automatic, Normal, Good, Excellent, Masterwork or Legendary. **Default:** Automatic.

Automatic means **Masterwork**, or **Excellent** when Itemization Overhaul is loaded. With Itemization Overhaul, Downgrade picks the quality tier from the budget and Itemization Overhaul rolls that tier's bonuses, so Excellent gives Rare items.

New gear starts at Normal quality, and leftover budget raises it from there. Pick Normal if you'd rather rerolled raiders put all their leftover budget into traits instead.

### Max traits added

**Range:** 0 to 5. **Default:** 2.

The most whitelisted traits one reroll can add to a pawn. 0 turns trait buying off, so all leftover budget after quality is discarded.

## Trait whitelist

Traits a reroll can buy with leftover budget. Each one is picked at random from the ticked traits the pawn can afford and that don't clash with a trait it already has. Traits a reroll added are taken away again on the pawn's next reroll.

The list shows every trait in the game, including traits from other mods, with a **Search** box, a **Show only ticked** filter and a **Cost (silver)** box per trait. Only the checkbox ticks a trait, so a stray click on a trait's name while scrolling does nothing.

**Default:** the starter list below, all ticked.

| Trait | What it does in a fight | Cost (silver) |
|---|---|---|
| Tough | Takes half damage | 600 |
| Nimble | Dodges melee hits much more often | 500 |
| Careful shooter | Aims longer, hits more often | 400 |
| Brawler | Better in melee (dislikes ranged weapons) | 300 |
| Trigger-happy | Shoots faster, less accurately | 300 |
| Iron-willed | Much less likely to break mentally under pressure | 300 |
| Jogger | Moves faster | 300 |
| Steadfast | Less likely to break mentally | 200 |
| Fast walker | Moves a bit faster | 200 |
| Bloodlust | Gets a mood boost from combat and killing | 200 |

To add a trait, tick it and give it a price. **A ticked trait costing 0 is never bought**: 0 means "not priced yet", not "free". In testing, after ticking Sanguine at 50 silver, a mercenary elite came out with Sanguine on two rerolls out of three.

**Reset to starter list** puts the list back to the table above and leaves every other setting alone.

## Compatibility

These options only appear when the mod they belong to is loaded.

### Reroll bionics added by Elite Raid Plus

**Default:** on. Shown only with Elite Raid Plus.

When on, the bionics Elite Raid Plus gave an elite raider are replaced like any other implant. When off, elite raiders keep **all** their implants. Their elite buffs, such as Death Refusal or a hit-count shield, are never touched either way.

This option is greyed out while **Reroll implants and bionics** is off, since every pawn keeps its implants then.

### Era-check jewelry and charms

**Default:** off. Shown only with Itemization Overhaul.

When on, Itemization Overhaul rings, necklaces and other jewelry above the era are replaced like other apparel. Charms carried in the inventory are never touched. **Relic** items always stay on the pawn, with this on or off, so a faction's reclaim-the-relic storyline keeps working.

## Item eras

Some mods don't give their weapons or apparel an era, so Downgrade treats them as **Spacer**. Others label sci-fi gear as low-tech. Either way, pick the right era here. An item's era decides whether a pawn keeps it in a reroll and which rerolls can hand it out.

- **With the search box empty**, the list shows the items with no era and every item you've changed.
- **Type in the search box** to find any other weapon or apparel and change its era. Each row has an era dropdown, starting from the item's own era.
- Picking the default era again removes your change.

**Default:** no changes. Items with no era count as Spacer, and every other item keeps its own era.

An example: V.O.I.D. labels its Voidtech skin, suit and undersuit as low-tech, so Medieval rerolls could hand them out. Search "voidtech", set all three to Spacer, and they're replaced instead of handed out.

## Unknown materials

Materials Downgrade doesn't know, usually from mods. A material's era decides which rerolls can make gear from it, and gear made of an above-era material is replaced. Each row has an era dropdown.

Downgrade knows these materials:

| Era | Materials |
|---|---|
| Neolithic | Wood, stone blocks, cloth, and animal leathers |
| Medieval | Adds steel, silver, gold, jade and wool |
| Industrial | Adds synthread, devilstrand and bioferrite |
| Spacer and above | Adds plasteel, hyperweave and uranium |

**Human leather is never used** for new gear in any era, and neither is leather from any other humanlike race, modded races included. A leather an animal also gives, such as lizardskin, is ordinary leather. Gear a pawn already wears in human leather is only replaced if it's above the era for another reason.

**Default:** a guess from the material's market value per unit:

| Value per unit | Starting era |
|---|---|
| up to 2.1 silver | Neolithic |
| up to 4 silver | Medieval |
| up to 6 silver | Industrial |
| up to 15 silver | Spacer |
| more | Ultra |

In our test games with the official expansions, the list held Component (Ultra) and Gray, Anomaly's labyrinth matter (Neolithic). No weapon or apparel is made from either, so you can leave them alone.

## Combat drugs

A reroll takes combat drugs above the era out of the pawn's inventory and removes their active effects. Addictions stay.

A drug counts as a combat drug when its effects help in a fight, pain reduction included: better consciousness, moving, sight or aim, faster attacks, less damage taken, and so on. Drugs that only affect mood, social, trade or learning are left alone, even above the era. Each row shows the drug's era, and a "(changed)" marker when you've overridden it.

**Default:** worked out from each drug's own effects. With the official expansions:

| Combat drugs (removed above their era) | Not combat drugs (always left alone) |
|---|---|
| Go-juice, wake-up, yayo, flake (Industrial) | Penoxycyline |
| Juggernaut serum, metalblood serum (Spacer) | Ambrosia |
| Luciferium (Ultra) | Mind-numb serum, voidsight serum |
| Beer, smokeleaf, psychite tea (Neolithic: they reduce pain, but nothing is below Neolithic, so they're never taken) | |

Untick a drug to let pawns keep it, or tick one to have it taken away. In testing, unticking go-juice let a colonist keep a go-juice dose through a reroll, and ticking it again had the next reroll take it.

To let pawns keep **every** drug, turn off **Remove combat drugs and their effects** under **What gets rerolled** instead. This list is then greyed out, and your ticks are kept for later.

## Reset all to defaults

**Reset all to defaults** asks first, then puts every setting on this page back to its default: Hostile pawns only, implants and drugs both rerolled, Automatic quality, 2 traits, the starter trait list, Elite Raid Plus bionics rerolled, jewelry left alone, and no item, material or drug changes. The last era you picked for rerolls is kept.

## For bug reports: the log and Dev Mode tools

Downgrade always writes one line to RimWorld's log for each pawn it rerolls: the pawn, the era, its budgets, what was removed and added, and which traits it bought. That's one line per click, never while the game runs, so there's nothing to switch on. If you report a bug, that line is the most useful thing to include.

With Dev Mode on, Debug actions has a **Downgrade** category:

- **Dry-run reroll:** click a pawn to log what a reroll would do, without changing anything. Picks are random, so the actual reroll may choose a different item with the same budget.
- **Log drugs and era parts:** logs how every drug is classified, which body parts each era offers, the excluded humanlike leathers, the unknown materials, and your trait list.

## Combat Extended

With Combat Extended, a rerolled gun's ammo is removed along with the gun, and the new ranged weapon comes loaded, with four spare magazines' worth of its ammo in the inventory (20 stone arrows for a recurve bow in testing). Nothing in the settings changes.

## Adding or removing the mod mid-colony

**Adding it:** the button is given to every humanlike race when the game starts, and Downgrade saves nothing until a pawn is first rerolled, so it's designed to be added to an existing colony. All our tests used new colonies or saves that already had the mod.

**Removing it:** Downgrade saves a small record on each rerolled pawn (its budget and the traits it was given), so rerolls stay fair across saves. Removing Downgrade from a colony hasn't been tested. Back up your save first if you try it. Removing Combat Extended or Itemization Overhaul from a colony with rerolled pawns was tested and works: the budgets survive.

**Turning its effect off without removing it:** untick every group under **Who can be rerolled**. Nobody gets the button, and the mod does nothing. Gear already rerolled stays as it is. To keep the button but leave implants or drugs alone, use **What gets rerolled** instead.
