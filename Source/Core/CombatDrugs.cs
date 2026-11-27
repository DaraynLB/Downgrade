using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace Downgrade
{
    /// <summary>
    /// Which drugs are combat drugs (FR-010, research R12): the player's override if there is one,
    /// otherwise a drug that improves a listed combat capacity or stat, or reduces pain.
    /// </summary>
    public static class CombatDrugs
    {
        private static readonly Dictionary<ThingDef, bool> autoCache = new Dictionary<ThingDef, bool>();
        private static List<ThingDef> allDrugs;

        private static DowngradeSettings Settings => DowngradeMod.Settings;

        /// <summary>Clear cached results. Called from <see cref="GearPools.Invalidate"/>.</summary>
        public static void Invalidate()
        {
            autoCache.Clear();
        }

        public static bool IsCombatDrug(ThingDef def)
        {
            if (def == null || !def.IsDrug)
                return false;
            if (Settings.combatDrugOverrides.TryGetValue(def.defName, out var forced))
                return forced;
            if (!autoCache.TryGetValue(def, out var auto))
            {
                auto = AutoDetect(def);
                autoCache[def] = auto;
            }
            return auto;
        }

        /// <summary>The automatic rule, ignoring overrides (the settings window shows it as the default).</summary>
        public static bool AutoDetect(ThingDef def)
        {
            var e = DowngradeDefOf.Downgrade_CombatEffects;
            foreach (var hd in EffectHediffs(def))
            {
                if (hd.stages == null)
                    continue;
                foreach (var stage in hd.stages)
                {
                    if (StageImproves(stage, e))
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Hediffs a drug gives when taken, minus its chemical's addiction and tolerance hediffs, which
        /// are never removed (FR-010). Ingested drugs give them through outcome doers; Anomaly serums
        /// are used, not ingested, and give them through a use effect (research R12).
        /// </summary>
        public static IEnumerable<HediffDef> EffectHediffs(ThingDef def)
        {
            if (def == null)
                yield break;
            var chemical = def.GetCompProperties<CompProperties_Drug>()?.chemical;

            var doers = def.ingestible?.outcomeDoers;
            if (doers != null)
            {
                foreach (var doer in doers)
                {
                    if (doer is IngestionOutcomeDoer_GiveHediff give && IsEffect(give.hediffDef, chemical))
                        yield return give.hediffDef;
                }
            }
            if (def.comps != null)
            {
                foreach (var comp in def.comps)
                {
                    if (comp is CompProperties_UseEffectAddHediff use && IsEffect(use.hediffDef, chemical))
                        yield return use.hediffDef;
                }
            }
        }

        private static bool IsEffect(HediffDef h, ChemicalDef chemical) =>
            h != null && h != chemical?.addictionHediff && h != chemical?.toleranceHediff;

        private static bool StageImproves(HediffStage stage, CombatEffectsDef e)
        {
            if (stage.capMods != null)
            {
                foreach (var m in stage.capMods)
                {
                    if (m.capacity != null && e.capacities.Contains(m.capacity) && (m.offset > 0f || m.postFactor > 1f))
                        return true;
                }
            }
            if (Improves(stage.statOffsets, e, offsets: true) || Improves(stage.statFactors, e, offsets: false))
                return true;
            return e.painReductionCounts && (stage.painFactor < 1f || stage.painOffset < 0f);
        }

        private static bool Improves(List<StatModifier> mods, CombatEffectsDef e, bool offsets)
        {
            if (mods == null)
                return false;
            foreach (var m in mods)
            {
                var entry = e.stats.FirstOrDefault(s => s.stat != null && s.stat == m.stat);
                if (entry == null)
                    continue;
                float neutral = offsets ? 0f : 1f;
                if (entry.lowerIsBetter ? m.value < neutral : m.value > neutral)
                    return true;
            }
            return false;
        }

        /// <summary>Every drug, for the settings window.</summary>
        public static List<ThingDef> AllDrugs()
        {
            allDrugs ??= DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => d.IsDrug)
                .OrderBy(d => d.label ?? d.defName)
                .ToList();
            return allDrugs;
        }
    }
}
