using RimWorld;
using Verse;
using Verse.AI.Group;

namespace Downgrade
{
    public enum PawnCategory
    {
        Colonist,
        Prisoner,
        Hostile,
        Trader,
        Visitor,
    }

    /// <summary>Who gets the Reroll button (FR-001, contracts/ui-contract.md "Eligible pawn").</summary>
    public static class Eligibility
    {
        public static PawnCategory CategoryOf(Pawn p)
        {
            if (p.IsColonist)
                return PawnCategory.Colonist;
            if (p.IsPrisonerOfColony)
                return PawnCategory.Prisoner;
            if (p.HostileTo(Faction.OfPlayer))
                return PawnCategory.Hostile;
            if (IsTrader(p))
                return PawnCategory.Trader;
            return PawnCategory.Visitor;
        }

        /// <summary>
        /// A trader kind, or any member of a trade caravan's group. Not GetTraderCaravanRole: it returns
        /// Guard for every humanlike that isn't a trader, so every visitor would count as a trader
        /// (found in T070 testing, 2026-11-27).
        /// </summary>
        private static bool IsTrader(Pawn p) =>
            (p.kindDef != null && p.kindDef.trader) || p.GetLord()?.LordJob is LordJob_TradeWithColony;

        /// <summary>Named boss or hero: the pawn's kind or any of its hediffs carries the marker (FR-026).</summary>
        public static bool IsExempt(Pawn p)
        {
            if (p.kindDef != null && p.kindDef.HasModExtension<RerollExemptExtension>())
                return true;
            var hediffs = p.health?.hediffSet?.hediffs;
            if (hediffs == null)
                return false;
            for (int i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i].def.HasModExtension<RerollExemptExtension>())
                    return true;
            }
            return false;
        }

        /// <summary>Living, on the current map, can carry gear, category enabled, not an exempt boss.</summary>
        public static bool IsEligible(Pawn p)
        {
            if (p == null || p.Dead || !p.Spawned || p.Map != Find.CurrentMap)
                return false;
            if (!p.RaceProps.Humanlike || p.apparel == null || p.equipment == null)
                return false;
            var settings = DowngradeMod.Settings;
            if (!settings.AllowsCategory(CategoryOf(p)))
                return false;
            return settings.allowNamedBosses || !IsExempt(p);
        }
    }
}
