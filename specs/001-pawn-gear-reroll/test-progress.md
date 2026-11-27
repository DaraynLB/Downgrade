# Test progress: 001 Pawn Gear Reroll

One line per step. Verdicts cite Player.log line numbers (L#) or a screenshot.

Build under test: 1.7 DLL deployed 2026-11-11 20:09:14.

| Date | Scenario | Step | Verdict | Evidence |
|---|---|---|---|---|
| 2026-11-13 | T007 / A1 | Clean load, 1.7.5005, Harmony + Core + DLCs + Downgrade | ✅ PASS | L244 `Loaded v1.0.0 … 4 humanlike races. CE=off IO=off`; L270 `Pools: 89 weapons, 699 apparel, 0 implants`; no Downgrade errors (only L198 Steam WorkshopItem error) |
| 2026-11-13 | T023 | Settings open/close, file unchanged | ◐ PARTIAL | Mod_Downgrade_DowngradeMod.xml identical after open/close; restart half still to do. Settings window empty as expected (T055 not built) |
| 2026-11-13 | US1 / FR-001 | Reroll button shown on hostile (Mercenary_Sniper) | ✅ PASS | Screenshot: "Reroll gear" gizmo in command bar |
| 2026-11-13 | A2 | Sniper rifle → Medieval ranged | ✅ PASS | L365 `removed [Gun_SniperRifle…] added [Bow_Recurve/Normal…]`; gear tab shows Recurve bow |
| 2026-11-13 | A2 | Armor → Medieval-or-lower | ✅ PASS | L365 GasMask → CeremonialCultistMask/WoolBison (FullHead/Overhead, Neolithic); FlakVest removed, slot empty per FR-008 (only Medieval Torso+Middle fit is PlateArmor, which needs Shell, blocked by kept cloth parka) |
| 2026-11-13 | A2 / FR-012 | Originals not dropped | ✅ PASS | Screenshot: nothing on the ground at the pawn after reroll |
| 2026-11-13 | US1 | Dry run before reroll | ❓ NOT RUN | Skipped; redo on next pawn |
| 2026-11-13 | US1 | Dry run changes nothing and matches the real reroll | ✅ PASS (budgets/removals) | L405 dry run Pak to Neolithic, L424 reroll: same budgets (W=255 A=533), removed and added lists. Extra: L386 dry run Proz (sniper) to Medieval → NerveSpiker (Anomaly, Medieval def) |
| 2026-11-13 | A3 | Melee above era → Neolithic melee, Neolithic materials | ✅ PASS | L424 LongSword → MeleeWeapon_Spear/WoodLog (Neolithic def, Neolithic stuff); CollarShirt+Pants → TribalA/Leather_Panthera (Neolithic); ShieldBelt removed, no Neolithic belt |
| 2026-11-13 | US5 sc.1 | Non-hostile (visitor) pawn has no button by default | ✅ PASS | Screenshot: Toad (Tribal_Warrior, The Guulogo Treaty, friendly) shows no Reroll gear button |
| 2026-11-13 | A4 | Hostile tribal with nothing above Medieval → message, no change | ✅ PASS | Log `Skip Trabe: nothing above Medieval.`; on-screen "Trabe has no gear above Medieval."; gear tab unchanged (Steel club, Jade x3). Note: Spawn pawn always uses the kind's default faction (friendly tribe); hostile tribal obtained via "Execute raid with faction..." (Thoosod, 20 pts; vanilla L462 "No raid strategy found" error is from low points, not Downgrade) |
| 2026-11-13 | A5 / SC-008 | Killed rerolled pawn drops no original above-era items | ✅ PASS | Screenshot: Garrote corpse wears hood/shirt/parka/pants; ground has Recurve bow, meals, go-juice; no sniper rifle, flak vest or gas mask |
| 2026-11-13 | A15 / SC-007 | No red errors from Downgrade | ❌ FAIL | L(21:35:53) `InvalidCastException: Unable to cast 'Verse.Corpse' to 'Verse.Pawn'` in ThingWithComps.GetGizmos on selecting the corpse: comp injected into corpse defs too (they carry `race`); `CompDowngrade.Pawn => (Pawn)parent`. Same cast in PostExposeData → saving with a humanlike corpse on the map would also throw |
| 2026-11-13 | #1 fix | Built and deployed (1.7 DLL 21:38:29); awaiting re-run | — | tasks.md T036a |
| 2026-11-13 | #1 re-run | Startup race count no longer counts corpse defs | ✅ PASS | Player.log L250 `Comp added to 2 humanlike races` (was 4) |
| 2026-11-13 | #1 re-run | Select corpse of rerolled pawn, no error | ✅ PASS | Screenshot of Big (dead) corpse selected; Player.log ERROR count 0 after reroll L317 |
| 2026-11-13 | #1 re-run | Save with humanlike corpses on map | ✅ PASS | dg-test.rws written 21:41, no errors; Big's corpse saved with downgradeRecord (budgets 530/260, givenThings pruned to the worn headdress, dropped Pila removed) |
| 2026-11-13 | T023 | Settings unchanged across restart | ✅ PASS | Mod_Downgrade_DowngradeMod.xml identical to pre-session snapshot after relaunch |
| 2026-11-13 | A2 (repeat) | Mercenary_Sniper "Big" to Medieval | ✅ PASS (rules) / ⚠ design question | L317 SniperRifle → Pila, AdvancedHelmet → TribalHeaddress/WoolSheep. Kept a Hyperweave **jacket** (Apparel_Jacket def is Medieval; Hyperweave stuff is Spacer) — existing gear is era-checked by def only; open question for the client |
| 2026-11-13 | #1 re-run | Reload save with corpses, select corpse | ✅ PASS | Player.log L338 `Loading game from file dg-test`; no errors or warnings after it (log ends L351); user confirms the corpse is fine |
| 2026-11-13 | US1 sc.6 | B&S loaded: 65 humanlike races, no Downgrade startup errors | ✅ PASS | Player.log L294/L320 |
| 2026-11-13 | US1 | Dry run vs real reroll (Cook, Viper Family, Medieval) | ⚠ NOTE | Same budget W=135 and removed [Gun_Revolver]; dry run picked Bow_Great, real reroll picked Pila. Picks are weighted-random by design, so a dry run predicts budgets and removals, not the exact item |
| 2026-11-13 | US1 sc.6 | Cook (Town_Guard, Viper Family) to Medieval | ◐ PARTIAL | Revolver → Pila; no apparel above Medieval, so body fit not exercised yet |
| 2026-11-13 | US1 sc.6 | Lamia (B&S xenotype, Viper Family) to Neolithic: every replacement wearable | ✅ PASS | Player.log L432: Jacket → Apparel_Parka/Cloth (Shell, Torso), CollarShirt+Pants → Apparel_TribalA/Cloth (OnSkin, Torso+Legs), BowlerHat → BS_Nisse_Cap/Cloth (modded B&S hat, Overhead), Pila → Bow_Great; all Neolithic defs, Cloth is Neolithic. Gear tab screenshot shows all three worn. Note: the Lamia keeps a Legs group (it spawned wearing pants), so the "body part missing" branch wasn't exercised |
| 2026-11-13 | T036b | Decision 15 (material era) built and deployed, 1.7 DLL 21:52:53 | — | awaiting dry-run check |
| 2026-11-13 | T036b / decision 15 | Dry run Medieval on Hákon (BS_Jotun_Hunter, Niflheim giant) | ✅ PASS | L437 removed only [Apparel_BasicShirt] (hyperweave, Spacer material on a Medieval def); steel barbarian armor and megasloth wool pants kept |
| 2026-11-13 | T036b / decision 15 | Dry run Neolithic on Hákon | ✅ PASS | L456 removed [BS_BarbarianArmor (steel), Apparel_BasicShirt, Apparel_Pants (wool)]; added Parka/Leather_Elephant, TribalA/Leather_Bear; Giant bow kept |
| 2026-11-13 | T036b + US1 sc.6 | Real reroll Hákon to Medieval; replacement fits a giant | ✅ PASS | L475 BasicShirt → CollarShirt/Leather_GuineaPig; gear tab shows it worn. Only red lines in session are vanilla (Steam WorkshopItem, low-points raid strategy) |
| 2026-11-14 | T040a | Batch log line built and deployed (1.7 DLL 09:47:08); game relaunched 09:48 | — | Player.log L300 Loaded, 65 races (B&S on), CE off |
| 2026-11-14 | A6 / US2 | 23 selected (20 Mercenary_Gunner + 2 muffalo + 1 scyther) show one Reroll button | ✅ PASS | Screenshot: "(various) x23", single "Reroll gear" gizmo |
| 2026-11-14 | A6 / US2 | Each gunner rerolled independently to Neolithic | ✅ PASS | L392–L791: 20 `Reroll` lines, each with its own budget and picks |
| 2026-11-14 | A6 / US2 sc.2 | Animals and mechanoid counted as skipped | ✅ PASS | L812 `Batch to Neolithic: 20 rerolled, 3 skipped (3 with no button) in 36 ms.`; on screen "Rerolled 20 pawn(s) to Neolithic. 3 skipped." |
| 2026-11-14 | SC-002 | No visible pause for 20 pawns | ✅ PASS | L812: 36 ms for the batch |
| 2026-11-14 | A7 / FR-002 | Last era written to settings | ✅ PASS | Mod_Downgrade_DowngradeMod.xml `<lastPickedEra>Neolithic</lastPickedEra>` |
| 2026-11-14 | note | Raj got Apparel_TribalA/Leather_Human (L749) | ⚠ design question | Human leather is Neolithic-legal; ask client whether to exclude it |
| 2026-11-14 | A6 | One era menu for the 23-pawn selection | ✅ PASS | Screenshot: single menu Neolithic (last used) / Medieval / Industrial / Spacer / Ultra |
| 2026-11-14 | A7 / FR-002 | "(last used)" right after the pick | ✅ PASS | Same screenshot: "Neolithic (last used)" |
| 2026-11-14 | A7 / FR-002 | "(last used)" after save and reload | ✅ PASS | L853 `Loading game from file dg-us2`; screenshot: Wilson's menu "Neolithic (last used)", tooltip "Last era: Neolithic." |
| 2026-11-14 | A15 | Errors in US2 window | ✅ none from Downgrade | Only L832/L874 Gene_553 warnings: a Big and Small world pawn (BS_AuthorityLord) whose Delicate trait points at an unsaved gene; never rerolled, not Downgrade |
| 2026-11-14 | A8 setup | Drifter as "poor pawn" | — procedure | 5 Drifters all `Skip …: nothing above Medieval` (L932–L1096): vanilla Drifters carry only Medieval-or-lower gear (correct, as A4). Used a Scavenger instead |
| 2026-11-14 | A8 / US3 | Rich vs poor pawn to Medieval | ✅ PASS | L1137 Costa (Scavenger) W=255 A=0 → crossbow Normal, no traits, pool 5 discarded 5. L891 Necro (Mercenary_Elite) W=355 A=450 → crossbow Good, pants Masterwork, trait fast walker 200 from pool 210, discarded 10. Gear-tab screenshot matches the last reroll |
| 2026-11-14 | A8 / FR-017 | Quality never above Masterwork | ✅ PASS | No Legendary in any of 11 US3 lines or the 20 US2 lines |
| 2026-11-14 | A9 / SC-003 | Same pawn rerolled 10× keeps its budget | ✅ PASS | L891, L1178, L1219, L1260, L1301, L1342, L1383, L1424, L1465, L1539 all W=355 A=450 I=0; apparel spend 285–435, no downward trend |
| 2026-11-14 | A9 / FR-018 | Previously added trait removed on the next reroll | ✅ PASS (log) | L1178 removed [… trait:SpeedOffset]; pool 60 too small for a new trait |
| 2026-11-14 | A9 / FR-018 | Trait removed in-game, not just in the plan | ✅ PASS | Bio screenshot: Necro traits = Cannibal only (no Fast walker) |
| 2026-11-14 | A14 / SC-006 | Budget unchanged after save and reload | ✅ PASS | L1574 `Loading game from file dg-us3`; L1591 Necro W=355 A=450 (same as L891–L1539); gear screenshot matches (Foxfur pants masterwork, heavy crossbow good) |
| 2026-11-14 | A15 / SC-007 | Whole US2+US3 session: no red errors from Downgrade | ✅ PASS | ERROR count 0 after startup apart from vanilla L198 Steam WorkshopItem |
| 2026-11-27 | setup | 1.7.5014, Harmony + Biotech + Anomaly + VE Framework + Big and Small (6), Downgrade last; CE off | — | L392 `Loaded … 65 humanlike races. CE=off`; L411 `Pools: 131 weapons, 675 apparel, 28 implants`. Only red lines: vanilla Steam WorkshopItem (L249–L289) |
| 2026-11-27 | T054 / R12 | Go-juice, wake-up, yayo, flake, luciferium = combat drugs | ✅ PASS | "Log drugs and era parts": L563 Flake, L579 GoJuice, L611 Luciferium, L723 WakeUp, L739 Yayo all `combat=yes (auto)` |
| 2026-11-27 | T054 / R12 | Penoxycyline not a combat drug | ✅ PASS | L659 `Penoxycyline: Industrial, combat=no (auto)` |
| 2026-11-27 | T054 / R12 | Anomaly serums (Metalblood ×0.5 incoming damage, Juggernaut ×1.5 melee damage) | ❌ FAIL (design gap) | L627 MetalbloodSerum, L595 JuggernautSerum `combat=no (auto)`: serums give their hediff through `CompProperties_UseEffectAddHediff`, which R12's auto-detection doesn't read |
| 2026-11-27 | note | Beer, smokeleaf, psychite tea `combat=yes` (pain reduction) | ⚠ doc mismatch | L547, L691, L675. Neolithic, so never above an offered era: no gameplay effect; research R12 says beer isn't one |
| 2026-11-27 | T054 / R8 | Era parts: Neolithic and Medieval offer peg leg, wooden foot, wooden hand; no arm part | ✅ PASS | L755, L771 `Leg=[PegLeg 1]; Foot=[WoodenFoot 1]; Hand=[WoodenHand 1]` (+ B&S mechanical-part equivalents). Peg leg priced 1 (its WoodLog source) |
| 2026-11-27 | T036c | No humanlike-race leather in any pool | ✅ PASS (0) / ❌ over-excludes | L835 `Humanlike leathers excluded: Leather_Human, Leather_Lizard. Pool candidates using them: 0.` Leather_Lizard is vanilla animal lizardskin (Races_Animal_MiscGroup/SquirrelGroup) that B&S Lamia also uses, so it must not be excluded |
| 2026-11-27 | T053b fix | Serum detection + leather narrowing built (DLLs 13:31); relaunched 13:31 | — | Player.log L392 Loaded, CE=off |
| 2026-11-27 | T053b | Metalblood and Juggernaut serum now combat drugs; mind-numb, voidsight still not | ✅ PASS | L624 JuggernautSerum, L656 MetalbloodSerum `combat=yes (auto)`; L672 MindNumbSerum, L736 VoidsightSerum `combat=no (auto)`; other drugs unchanged |
| 2026-11-27 | T036c | Lizardskin back in the pools | ✅ PASS | L418 apparel pool 675 → 715 |
| 2026-11-27 | T036c | Human leather still excluded | ❌ FAIL | L864 `Humanlike leathers excluded: . Pool candidates using them: 0.`: Anomaly's Gorehulk (ToolUser entity) gives Leather_Human, so "minus non-humanlike races" removed it. Fixed: subtract only `race.Animal` leathers; rebuilt, awaiting re-run |
| 2026-11-27 | T036c re-run | Animal-only exception built (DLL 13:33); relaunched 13:38 | — | L392 Loaded, CE=off |
| 2026-11-27 | T036c | Human leather excluded, lizardskin allowed | ✅ PASS | L814 `Humanlike leathers excluded: Leather_Human. Pool candidates using them: 0.`; L418 apparel pool 695 (715 with human leather, 675 without lizardskin) |
| 2026-11-27 | A10 | BionicArm with no Medieval arm part → natural arm | ✅ PASS | L830 Rhae (Mercenary_Gunner) removed `BionicArm`, added `natural@right shoulder`; Health tab screenshot: no arm entry, Manipulation 100% |
| 2026-11-27 | A10 | Brain implant (Painstopper) removed | ✅ PASS | L830 removed `Painstopper`; Health tab screenshot after shows it gone |
| 2026-11-27 | A10 | Go-juice high removed, addiction kept | ✅ PASS | L830 removed `GoJuiceHigh`, no addiction in removed; screenshot: only "Go-juice addiction (50%)" remains |
| 2026-11-27 | A10 | Implant budget feeds traits | ✅ PASS | L830 I=1250 (gear 0), traits bloodlust 200 + tough 600 from pool 1270, discarded 470 |
| 2026-11-27 | A10 | Inventory go-juice removed, penoxycyline kept | ❓ NOT RUN | No debug action puts items in a pawn's inventory. Go-juice: use a Mercenary_Elite (80% chance of 1–2 combat drugs). Penoxycyline: no raider carries it; needs a colonist (drug policy "take to inventory"), so deferred to A10b/A11 once US5 lets colonists be rerolled |
| 2026-11-27 | note | Heavy crossbow is `VFEM_Bow_HeavyCrossbow` | — | Bundled by Big and Small – Races ("Grabbed from VEF Medieval"); explains the earlier "VFE Medieval" note |
| 2026-11-27 | T054 | Prosthetic leg → peg leg, Medieval | ✅ PASS | L863 Souta (Mercenary_Elite) removed `SimpleProstheticLeg`, added `PegLeg@right leg`; Health screenshot after: "Right leg: Peg leg", Moving 92% → 80% |
| 2026-11-27 | T054 / decision 16 | Hostile mechanitor keeps its mechlink | ✅ PASS | L863 `MechlinkImplant` not in removed; Health screenshots before and after both show "Brain: Mechlink" |
| 2026-11-27 | A10 | Combat drug in inventory removed, other inventory kept | ✅ PASS | Before: Yayo x2 + Simple meal x3; L863 removed `Yayo`; Gear screenshot after: only Simple meal x3 |
| 2026-11-27 | A10 (extra) | Spawned bionic ear with no Medieval ear part → natural ear | ✅ PASS | L863 removed `BionicEar`, added `natural@right ear`; Health after: no ear entry, Hearing 119% → 100% |
| 2026-11-27 | A2 (repeat) | Above-era gear replaced, Medieval-or-lower kept | ✅ PASS | L863 LMG → heavy crossbow (Excellent), flak vest/pants + smokepop belt removed, wolfskin pants (Masterwork) added; cloth T-shirt and panthera jacket kept (Gear screenshot). Traits careful shooter 400 + nimble 500 from pool 1409 |
| 2026-11-27 | T054 | Prosthetic leg, Neolithic | ❓ NOT RUN | No dry-run line in the window (step 5 skipped); needs a fresh pawn |
| 2026-11-27 | T054 | Prosthetic leg → peg leg, Neolithic | ✅ PASS | L896 Grave (Mercenary_Gunner) removed `SimpleProstheticLeg`, added `PegLeg@left leg`; Health screenshot "Left leg: Peg leg". Spawned smokeleaf/alcohol dependence and tolerance kept (addictions never removed) |
| 2026-11-27 | A15 / SC-007 | Whole session: no red errors from Downgrade | ✅ PASS | Only vanilla Steam WorkshopItem errors (L249–L289) and L466 `Sarandiel already has trait PsychicSensitivity` (a Big and Small world pawn at load, before any reroll) |
| 2026-11-27 | wrap-up | T036c, T053b, T054 done | — | A10 penoxycyline-in-inventory check moved to T063 (needs a colonist) |
