# Downgrade — Progress Update, November 27

## What we're building

You play era-themed scenarios, and some factions keep breaking the theme: V.O.I.D. arrives with ultra-tech weapons and implants, the Horax cult with Spacer gear, the Empire with Ultra tech. You wanted those pawns to stay numerous and aggressive, but with weapons, armor, implants and drugs on equal footing with your colony's era.

Downgrade's first version is built and tested. It adds a **Reroll gear** button to pawns. You select one pawn or a whole raid, pick an era, and everything they carry above it is replaced with era gear paid for with the value of what was taken. Leftover budget raises quality and then buys combat traits from a list you control. Nothing is dropped, so it can't be farmed for loot. It ships for both **RimWorld 1.6 and 1.7**, and the game loads the right build automatically.

## What we tested

Every result below came from a real running game and was checked against the mod's own log, which writes one line for every pawn it rerolls. Testing ran on November 13, 14 and 27, on RimWorld 1.7 (builds 5005 to 5021) and 1.6 (build 4871).

**The basic reroll (1.7).** A mercenary sniper rerolled to Medieval lost a sniper rifle, gas mask and flak vest, and got a recurve bow and a ceremonial cultist mask. Nothing medieval fit the vest's slot under the parka it kept, so that slot stayed empty, which is how we agreed it should work. A longsword became a wooden spear on a Neolithic reroll, and a shield belt was simply removed. A tribal raider with nothing above Medieval was left alone, with the message "Trabe has no gear above Medieval." When a rerolled pawn was killed, its corpse dropped only the new gear: no sniper rifle, flak vest or gas mask anywhere.

**Whole raids (1.7).** We selected 20 mercenaries, 2 muffalo and a scyther together. One button appeared, one era menu, and one click rerolled all 20 mercenaries, each with its own budget, in 36 milliseconds. The animals and the mechanoid were skipped and counted in the message.

**Budgets and fairness (1.7).** A scavenger whose only above-era item was its gun (weapon budget 255) got a normal-quality crossbow and no traits. A mercenary elite (weapon 355, apparel 450) got a good-quality crossbow, masterwork pants and the Fast walker trait. We rerolled that elite ten times. The budget stayed at exactly 355 and 450 every time, with no downward drift, and each reroll took away the trait the previous one had added. The budget also survived a save and reload. Quality never went above Masterwork.

**Modded bodies (1.7, Big and Small).** A Jotun giant and a lamia were rerolled, and every replacement was something their bodies could wear, including a modded Big and Small hat.

**Implants and drugs (1.7).** A bionic arm with no medieval equivalent became a natural arm, a bionic ear a natural ear, and a simple prosthetic leg a peg leg (movement 92% → 80%). A painstopper was removed, and a hostile mechanitor kept its mechlink. A go-juice high was removed while the go-juice addiction stayed. Yayo in an inventory was taken, and the simple meals next to it were kept.

**Colonists and the settings window (1.7).** Ticking Colonists gave a colonist the button, and rerolling asked first. Cancel changed nothing, and Reroll replaced the colonist's synthread clothes with tribal wear. Unticking go-juice as a combat drug let the colonist keep it through a reroll, and penoxycyline was never taken. Sanguine, ticked at 50 silver, was bought on two rerolls out of three. Every setting survived a full restart, and Reset all to defaults put everything back.

**Combat Extended and Itemization Overhaul (1.6).** Neither mod has a 1.7 version, so these ran on 1.6. A bolt-action rifle and its .303 ammo were replaced by an excellent recurve bow with 20 stone arrows. A knife carried in the inventory became a spear, back in the inventory. With Itemization Overhaul, nothing went above Excellent, and the new items came with Itemization Overhaul's own Rare names and bonuses (Wolf Reaver, Hell Carapace). A relic ring stayed on the pawn while an ordinary ring above the era was replaced, and Apex champions only got the button once you allow bosses.

**V.O.I.D., Elite Raid Plus and Isekai (1.6, re-checked on 1.7).** A V.O.I.D. elite rerolled to Medieval lost its ultra-tech machine gun, power armor and more than fifty implants. It got a masterwork pila, silver plate armor, two peg legs and natural organs, and stayed on its feet. An Elite Raid Plus elite kept its elite buff through every reroll. With the bionics setting off, an elite kept all its implants, and with it on, its Voidtech eye became a natural eye. Isekai ranks, levels and RPG hediffs were never touched, and Isekai's monsters never got the button.

**Saves and clean loading.** We loaded a save made with Combat Extended and Itemization Overhaul without them. Downgrade raised no errors, and a pawn's recorded budget survived two more saves. With only Harmony and Downgrade loaded on 1.6, there were zero errors. Apart from the corpse error in the list below, which was fixed on the first day, Downgrade wrote no red errors to the log in any session.

## Issues we found (and fixed)

None of these ever reached players: the mod hasn't been published yet.

- **Selecting a corpse caused an error.** The button's code was attached to corpses as well as living pawns. It now only goes on living pawns, and saving with corpses on the map works.
- **A hyperweave jacket survived a Medieval reroll.** Gear was era-checked by the item alone, and a jacket is Medieval. Now the material counts too (your decision 15).
- **A raider got a tribal outfit of human leather.** Human leather is now never used, nor leather from any humanlike race (decision 17). Our first fix also blocked lizardskin, which lamias share with ordinary lizards. A second fix let animal leathers back in.
- **Anomaly's serums weren't counted as combat drugs.** They apply their effect differently from other drugs, so the detection missed them. Metalblood and juggernaut serum now count, and mind-numb and voidsight serum correctly don't.
- **The item era list showed ten turret guns.** They can never be carried, so they're hidden now.
- **Bioferrite was guessed to be Neolithic,** so tribal rerolls could hand out bioferrite gear. It's Industrial now (decision 20).
- **A relic ring was replaced.** Itemization Overhaul rings have no quality, so their Relic tier wasn't recognized. Downgrade now reads the relic marker directly.
- **Visitors never got the button,** even with Visitors ticked. The game reports every visitor as a caravan guard, so all of them counted as traders. Downgrade now checks whether a pawn is actually part of a trade caravan.
- **A V.O.I.D. elite collapsed after its reroll.** Its archotech legs were removed before the peg legs went on, and in that moment the game decided it couldn't stand. It dropped its new bow and supplies. Legs are now swapped in one step, and the elite stays on its feet.
- **V.O.I.D.'s Voidtech skin was handed out in Medieval rerolls,** because V.O.I.D. labels it low-tech. The item era list can now find any weapon or apparel so you can raise its era (decision 18).
- **A trait was bought for free.** A stray click on a trait's name ticked it at cost 0. Now only the checkbox ticks a trait, and a cost-0 trait is never bought (decision 19).

## Decisions you made

On November 5:

1. Modded materials with no era get an era dropdown in the settings, starting from a price-based guess.
2. The budget is the value of the above-era items being replaced, for every pawn.
3. The starter trait list and prices were accepted as proposed.
4. Items with no era count as Spacer, adjustable in the settings.
5. What traders sell is out of scope.
6. With Itemization Overhaul, quality tops out at Excellent (Rare).
7. Downgrade picks the tier from the budget, and Itemization Overhaul rolls the bonuses.
8. Named bosses and heroes are left alone by default, with a setting to allow them.
9. Jewelry and charms are left alone by default, with a toggle to era-check them.
10. Relics are always left on the pawn.

Later, mostly prompted by testing:

11. Combat drugs are the ones that help in a fight, pain reduction included, detected automatically with a per-drug override.
12. Grenades and one-shot launchers are never handed out as replacements.
13. A weapon carried in the inventory is replaced too, and its replacement goes back into the inventory.
14. Each replaced item gets a share of its category's budget in proportion to its value, and unspent shares carry over.
15. Gear in an above-era material counts as above the era.
16. A hostile mechanitor keeps its mechlink.
17. Human leather is never used, nor any humanlike race's leather.
18. The item era list can find any weapon or apparel.
19. A trait costing 0 is never bought, and only the checkbox ticks a trait.
20. Bioferrite is Industrial.
21. The RimWorld logo stays in the Workshop art.
22. The new artwork, with the dog pressing the Downgrade button, is the Workshop preview.

## Where this leaves it

Downgrade is done and tested on RimWorld 1.7, with Combat Extended and Itemization Overhaul tested on 1.6. The player's settings guide and the Workshop description are written. Next is publishing: pushing the code to GitHub and uploading to the Workshop.

Not tested this round, stated plainly:

- **Prisoners,** and **traders with the Traders setting ticked.** The button appears through the same check that passed for colonists and visitors, but we didn't reroll a prisoner or a trader.
- **The Isekai Guild's hero.** It has no marker the mod can recognize, so it isn't exempt yet. It only visits on a friendly quest after day 30, and with Visitors ticked it would get the button like any visitor.
- **Empire and Horax cult pawns specifically.** Their gear follows the same rules as everything we tested, but we didn't reroll one of their pawns.
- **Removing Downgrade itself from a colony,** and **loading a 1.6 save in 1.7.**

Small things you might notice:

- A drug a raider is holding in its hands at the moment of the reroll stays. Only the inventory is checked. Raiders only hold a drug briefly, just before taking it.
- V.O.I.D.'s thrumbo cloak hood is still handed out in Medieval rerolls, because V.O.I.D. labels it Medieval or lower. Set it to Spacer in the item era list if you'd rather it didn't appear.
- Dev Mode's dry run shows the right budgets and what will be removed, but the reroll picks items at random, so the real reroll can choose a different item for the same money.
