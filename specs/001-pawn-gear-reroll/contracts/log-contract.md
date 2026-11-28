# Log Contract

In-game testing (the `rimworld-mod-testing` workflow) reads `Player.log` for evidence. Every line
starts with `[Downgrade]` (except the planning-failure stack trace below), and the formats below are stable.

| When | Level | Format |
|---|---|---|
| Startup | Message | `[Downgrade] Loaded v{version}. Comp added to {n} humanlike races. CE={on/off} IO={on/off} ERP={on/off} Isekai={on/off}.` |
| Startup, data | Message | `[Downgrade] Pools: {w} weapons, {a} apparel, {i} implants. Unlabeled items: {u}. Unknown materials: {m}.` |
| Each pawn rerolled | Message | `[Downgrade] Reroll {pawnLabel} ({kindDef}, {faction}) to {era}: budget W={w} (gear {g}, quality {q}) A={a} (gear {g}, quality {q}) I={i} (gear {g}, quality {q}); removed [{defs}]; added [{def/stuff/quality}]; traits [{trait cost}, …] from pool {p}; discarded {d}.` |
| Dry run (Dev Mode) | Message | `[Downgrade] Dry run {pawnLabel} ({kindDef}, {faction}) to {era}: ` then the same text as a reroll line, or `nothing above {era}.` Nothing is applied |
| "Log drugs and era parts" (Dev Mode) | Message | One `[Downgrade] Drug {defName}: {era}, combat={yes/no} ({auto/override}).` per drug, then one `[Downgrade] Era parts for {era}: {BodyPartDef}=[{hediffDef} {price}, …]; ….` per offered era, then `[Downgrade] Humanlike leathers excluded: {defName}, …. Pool candidates using them: {n}.` (T036d; n is 0 when PRD decision 17 holds), then `[Downgrade] Trait whitelist in memory: {defName:degree}={label} {cost}[ off], ….` (T056a), then one `[Downgrade] Material {defName}: {era} ({guess/override}), pool candidates Neolithic={n} Medieval={n} Industrial={n} Spacer={n} Ultra={n}.` per unknown material (T063a) |
| Rollback step failed | Error | `[Downgrade] Rollback of {step} failed for {pawnLabel}: {exception}` (an invariant break: the pawn may not be fully restored) |
| After each Reroll click (one or many pawns) | Message | `[Downgrade] Batch to {era}: {r} rerolled, {s} skipped ({n} with no button) in {ms} ms.` ({s} includes {n}; {ms} covers planning and applying every pawn) |
| Pawn skipped, nothing above era | Message | `[Downgrade] Skip {pawnLabel}: nothing above {era}.` |
| Reroll failed, pawn unchanged | Warning | `[Downgrade] Reroll failed for {pawnLabel}, left unchanged: {exception message}` |
| Reroll failed while planning | Message | Right after the warning above, the full exception and stack trace as a plain line with no `[Downgrade]` prefix (for bug reports) |
| CE ammo given | Message | `[Downgrade] CE ammo {ammoDef} x{count} for {weaponDef}.` |
| Compat module error | Warning | `[Downgrade] {Module} compat disabled: {reason}` (once per session) |

Logging is always on, since it's one line per reroll and never per tick. Errors are logged with
`Log.Warning`, not `Log.Error`, unless Downgrade's own invariants break.
