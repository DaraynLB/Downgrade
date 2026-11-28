# Downgrade — Progress Update, November 27: Keeping Implants and Drugs

## What we're building

A player asked on the Workshop page: "Could we get a mod option to ignore implants and drug effects? To preserve difficulty." Until now, a reroll always replaced implants above the era and always took away combat drugs and their highs. There was no way to keep a raider's bionics while still swapping its laser rifle for a bow.

Downgrade now has a **What gets rerolled** section in its settings, right after **Who can be rerolled**, with two options:

- **Reroll implants and bionics**
- **Remove combat drugs and their effects**

Both are on by default, so nothing changes unless a player turns one off. With one off, every pawn keeps that part as it arrived. Its weapons and armor still follow the era.

## What we tested

Everything below ran on RimWorld 1.7 with V.O.I.D., Elite Raid Plus and Isekai loaded, and was checked against the mod's log.

**Defaults.** A V.O.I.D. elite on a go-juice high, rerolled to Medieval with both options on, lost its fifty implants (two peg legs and natural organs instead) and its high, exactly as before. Its implant budget was 663,850 silver.

**Implants off.** Another V.O.I.D. elite kept every one of its Voidtech implants. Its machine gun, power armor and go-juice high were still replaced, and its implant budget was 0. Its two traits came only from what its gun and armor were worth. In the settings, the Elite Raid Plus bionics option greyed out, with its tooltip explaining why.

**Drugs off.** A mercenary elite with go-juice and yayo in its pack and a go-juice high kept all three. Its hellcat rifle and power armor were replaced, and its power claw became a wooden hand, because implants were still on. The Combat drugs list greyed out, and clicking a tick changed nothing.

**Turning implants off and on again.** Turning implants off doesn't lose a pawn's implant budget. We rerolled the same elite with implants on (663,850), then off (0, peg legs left alone), then on again: 663,850 came back. An elite whose very first reroll had implants off also found its full 663,850 once implants were turned on.

**Both off.** A tribal raider whose only above-era things were a bionic arm and a go-juice high was left alone: "Orange has no gear above Medieval." Both stayed.

**Reset.** Unticking go-juice in the Combat drugs list survived turning drug removal off and on again. **Reset all to defaults** turned both options back on and cleared the go-juice change.

## Issues we found (and fixed)

- **A second reroll could leave a pawn without legs.** Testing the budget above meant rerolling the same pawn several times. On the third reroll, an elite that already had Downgrade's peg legs collapsed: both legs showed as freshly removed, and it was bleeding out. The new peg legs went on top of the old ones, and RimWorld merges two identical parts on the same limb into one, so removing the "old" one left nothing. Downgrade now keeps a part that's already the right one. A fresh elite rerolled twice afterwards kept both peg legs and stayed Healthy. The bug was older than today's change, dating from an earlier fix to stop pawns falling over when their legs were swapped. It hit any pawn rerolled again after getting Downgrade's peg legs, wooden feet or wooden hands.
- **The Workshop description wouldn't save.** Steam rejected it without a clear message because it was just over its 8,000-character limit. Browsers count each line break as two characters. It's trimmed to about 7,700 now, and saving works. The "Check out DaraynLb's Other Mods" banner is hosted on imgur, because Steam didn't show the copy hosted on GitHub.

## Decisions you made

1. **Two options**, one for implants and one for drugs.
2. **Global:** they apply to every pawn, not per group.
3. **Both on by default.** Your first answer was "default off". After seeing both options together, you chose on, so the mod behaves as before until a player turns one off.
4. **All or nothing:** with implants off, every implant stays, and with drugs off, both the doses and the effects stay.
5. **Kept implants buy nothing:** they add no budget, so augmented pawns get fewer traits.
6. **Grey out what doesn't apply:** the Elite Raid Plus bionics option while implants are off, and the Combat drugs list while drugs are off.
7. **A new "What gets rerolled" section** after "Who can be rerolled".

Also today: the new Workshop artwork with the dog pressing the Downgrade button.

## Where this leaves it

Both options work on RimWorld 1.7, the leg bug is fixed, and the settings guide, Workshop description and README now cover the new section.

Not tested this round: **RimWorld 1.6.** You decided to skip the 1.6 check, since few players are still on it. The 1.6 version is still included, and these options have been tested on 1.7 only. Everything tested earlier on 1.6, including Combat Extended and Itemization Overhaul, is unchanged.

Next is publishing the update: committing these changes, merging them on GitHub, and uploading to the Workshop.
