using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Downgrade
{
    /// <summary>
    /// What counts as a combat effect when detecting combat drugs (research R12). Instance:
    /// Downgrade_CombatEffects. Field names are a public contract (contracts/mod-extension-contract.md).
    /// </summary>
    public class CombatEffectsDef : Def
    {
        /// <summary>Capacities whose improvement makes a drug a combat drug.</summary>
        public List<PawnCapacityDef> capacities = new List<PawnCapacityDef>();

        /// <summary>Stats whose improvement makes a drug a combat drug.</summary>
        public List<CombatStatEntry> stats = new List<CombatStatEntry>();

        /// <summary>Pain reduction alone makes a drug a combat drug.</summary>
        public bool painReductionCounts = true;
    }

    public class CombatStatEntry
    {
        public StatDef stat;

        /// <summary>True for stats where lower is better (cooldowns, incoming damage).</summary>
        public bool lowerIsBetter;
    }
}
