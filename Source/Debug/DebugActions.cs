using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using Verse;

namespace Downgrade
{
    /// <summary>Dev Mode tools for checking budget math from Player.log (plan.md "Testing").</summary>
    public static class DebugActions
    {
        [DebugAction("Downgrade", "Dry-run reroll", actionType = DebugActionType.ToolMapForPawns,
            allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void DryRun(Pawn p)
        {
            if (p?.RaceProps?.Humanlike != true)
                return;
            var options = Eras.OfferedEras
                .Select(era => new FloatMenuOption(Eras.Label(era), () => DLog.DryRun(RerollPlanner.Plan(p, era))))
                .ToList();
            Find.WindowStack.Add(new FloatMenu(options));
        }

        /// <summary>T054: shows the combat-drug classification and the era body parts without a reroll.</summary>
        [DebugAction("Downgrade", "Log drugs and era parts", allowedGameStates = AllowedGameStates.Playing)]
        private static void LogDrugsAndParts()
        {
            foreach (var d in CombatDrugs.AllDrugs())
            {
                bool overridden = DowngradeMod.Settings.combatDrugOverrides.ContainsKey(d.defName);
                DLog.DrugClass(d, Eras.EffectiveEra(d), CombatDrugs.IsCombatDrug(d), overridden);
            }
            foreach (var era in Eras.OfferedEras)
            {
                var parts = DefDatabase<BodyPartDef>.AllDefsListForReading
                    .Select(bp => (bp, list: GearPools.BodyParts(bp, era)))
                    .Where(x => x.list.Count > 0)
                    .Select(x => $"{x.bp.defName}=[{string.Join(", ", x.list.Select(c => $"{c.hediff.defName} {c.price:0}"))}]");
                DLog.EraParts(era, parts);
            }

            // T036d: proves PRD decision 17 from the log (expect 0).
            var leathers = Eras.HumanlikeLeathers();
            int usingThem = Eras.OfferedEras
                .SelectMany(era => GearPools.Ranged(era).Concat(GearPools.Melee(era)).Concat(GearPools.Apparel(era)))
                .Count(c => c.stuff != null && leathers.Contains(c.stuff));
            DLog.HumanLeather(leathers.Select(l => l.defName).OrderBy(n => n), usingThem);

            // T056a: the whitelist exactly as the planner sees it (key, label, cost, on/off).
            DLog.TraitWhitelist(DowngradeMod.Settings.traitCosts.Select(kv =>
            {
                string label = DowngradeSettings.TryParseTraitKey(kv.Key, out var td, out int deg)
                    ? td.degreeDatas.First(d => d.degree == deg).label : "?";
                return $"{kv.Key}={label} {kv.Value?.cost}{(kv.Value != null && kv.Value.enabled ? "" : " off")}";
            }));

            // T063a: shows that an unknown material's era setting changes which eras' pools use it.
            foreach (var stuff in Eras.UnknownStuffs())
            {
                var perEra = Eras.OfferedEras.Select(era =>
                    $"{Eras.Label(era)}={GearPools.Ranged(era).Concat(GearPools.Melee(era)).Concat(GearPools.Apparel(era)).Count(c => c.stuff == stuff)}");
                bool overridden = DowngradeMod.Settings.stuffEraOverrides.ContainsKey(stuff.defName);
                DLog.UnknownMaterial(stuff, Eras.StuffEra(stuff), overridden, perEra);
            }
        }

        [DebugAction("Downgrade", "Toggle forced reroll failure", allowedGameStates = AllowedGameStates.Playing)]
        private static void ToggleForcedFailure()
        {
            RerollExecutor.debugFailAfterFirstPut = !RerollExecutor.debugFailAfterFirstPut;
            Messages.Message("Downgrade forced failure: " + (RerollExecutor.debugFailAfterFirstPut ? "ON" : "off"),
                RimWorld.MessageTypeDefOf.NeutralEvent, historical: false);
        }
    }
}
