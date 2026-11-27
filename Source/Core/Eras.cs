using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace Downgrade
{
    /// <summary>Era rules for items and materials (data-model.md "Era", research R3/R6).</summary>
    public static class Eras
    {
        public static readonly TechLevel[] OfferedEras =
        {
            TechLevel.Neolithic, TechLevel.Medieval, TechLevel.Industrial, TechLevel.Spacer, TechLevel.Ultra
        };

        /// <summary>An item with no era label counts as this (FR-006).</summary>
        public const TechLevel UnlabeledEra = TechLevel.Spacer;

        private static DowngradeSettings Settings => DowngradeMod.Settings;

        private static Dictionary<string, TechLevel> stuffTable;
        private static List<ThingDef> unlabeledItems;
        private static List<ThingDef> unknownStuffs;

        public static string Label(TechLevel era) => era.ToStringHuman().CapitalizeFirst();

        // ---------- Items ----------

        /// <summary>The def's own era with no player override: techLevel, with Undefined as Spacer.</summary>
        public static TechLevel DefaultEra(ThingDef def)
        {
            var tl = def.techLevel;
            if (tl == TechLevel.Undefined)
                return UnlabeledEra;
            if (tl == TechLevel.Animal)
                return TechLevel.Neolithic;
            return tl; // Archotech stays Archotech: above every offered era.
        }

        public static TechLevel EffectiveEra(ThingDef def)
        {
            if (Settings.itemEraOverrides.TryGetValue(def.defName, out var era))
                return era;
            return DefaultEra(def);
        }

        public static bool IsAbove(ThingDef def, TechLevel era) => EffectiveEra(def) > era;

        public static bool IsGearCandidateDef(ThingDef def) =>
            def.IsApparel || (def.equipmentType == EquipmentType.Primary && !def.weaponTags.NullOrEmpty());

        /// <summary>Weapons and apparel that declare no tech level, for the settings window.</summary>
        public static List<ThingDef> UnlabeledItems()
        {
            unlabeledItems ??= DefDatabase<ThingDef>.AllDefsListForReading
                // destroyOnDrop: turret guns and the like, which no pawn can keep or be given.
                .Where(d => d.techLevel == TechLevel.Undefined && IsGearCandidateDef(d) && !d.destroyOnDrop)
                .OrderBy(d => d.label ?? d.defName)
                .ToList();
            return unlabeledItems;
        }

        private static List<ThingDef> allGearItems;

        /// <summary>Every weapon and apparel a pawn can keep, for the settings window's search (PRD decision 18).</summary>
        public static List<ThingDef> AllGearItems()
        {
            allGearItems ??= DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => IsGearCandidateDef(d) && !d.destroyOnDrop)
                .OrderBy(d => d.label ?? d.defName)
                .ToList();
            return allGearItems;
        }

        // ---------- Implants (research R3, R8) ----------

        private static readonly Dictionary<HediffDef, ThingDef> implantSources = new Dictionary<HediffDef, ThingDef>();

        /// <summary>
        /// The item an implant hediff comes from: its spawn-on-removal ThingDef, else the product or the
        /// non-medicine fixed ingredient of a recipe that installs it. Null when there is none (Elite Raid
        /// Plus buffs, Isekai effects, drug highs), which makes the hediff not a rerollable implant.
        /// </summary>
        public static ThingDef ImplantSourceDef(HediffDef def)
        {
            if (def == null)
                return null;
            if (implantSources.TryGetValue(def, out var src))
                return src;
            src = def.spawnThingOnRemoved ?? RecipeSource(def);
            implantSources[def] = src;
            return src;
        }

        private static ThingDef RecipeSource(HediffDef def)
        {
            foreach (var r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r.addsHediff != def)
                    continue;
                var product = r.products?.FirstOrDefault(p => p.thingDef != null)?.thingDef;
                if (product != null)
                    return product;
                if (r.ingredients == null)
                    continue;
                foreach (var ing in r.ingredients)
                {
                    if (ing.IsFixedIngredient && ing.FixedIngredient != null && !ing.FixedIngredient.IsMedicine)
                        return ing.FixedIngredient;
                }
            }
            return null;
        }

        /// <summary>Added body parts and implants that come from an item. Only these are ever rerolled (FR-024, FR-025).</summary>
        public static bool IsRerollableImplant(Hediff h) =>
            h?.def != null && h.def.countsAsAddedPartOrImplant && ImplantSourceDef(h.def) != null;

        /// <summary>
        /// An implant's era is its source item's. A source that is a raw material (the peg leg's wood log
        /// declares no tech level) uses the material table instead, so wooden parts count as Neolithic
        /// rather than unlabeled. No source at all counts as Spacer.
        /// </summary>
        public static TechLevel EffectiveEra(HediffDef def)
        {
            var src = ImplantSourceDef(def);
            if (src == null)
                return UnlabeledEra;
            if (src.IsStuff && src.techLevel == TechLevel.Undefined && !Settings.itemEraOverrides.ContainsKey(src.defName))
                return StuffEra(src);
            return EffectiveEra(src);
        }

        public static bool IsAbove(HediffDef def, TechLevel era) => EffectiveEra(def) > era;

        // ---------- Materials ----------

        private static Dictionary<string, TechLevel> StuffTable
        {
            get
            {
                if (stuffTable != null)
                    return stuffTable;
                stuffTable = new Dictionary<string, TechLevel>();
                var def = DowngradeDefOf.Downgrade_MaterialEras;
                // Lowest era wins, so add from Ultra down.
                Add(def.ultra, TechLevel.Ultra);
                Add(def.spacer, TechLevel.Spacer);
                Add(def.industrial, TechLevel.Industrial);
                Add(def.medieval, TechLevel.Medieval);
                Add(def.neolithic, TechLevel.Neolithic);
                return stuffTable;
            }
        }

        private static void Add(List<string> names, TechLevel era)
        {
            if (names == null)
                return;
            foreach (var n in names)
                stuffTable[n] = era;
        }

        public static bool InMaterialTable(ThingDef stuff) => StuffTable.ContainsKey(stuff.defName);

        public static TechLevel GuessStuffEra(ThingDef stuff)
        {
            var t = DowngradeDefOf.Downgrade_MaterialEras.priceThresholds;
            float v = stuff.BaseMarketValue;
            if (v <= t.neolithic) return TechLevel.Neolithic;
            if (v <= t.medieval) return TechLevel.Medieval;
            if (v <= t.industrial) return TechLevel.Industrial;
            if (v <= t.spacer) return TechLevel.Spacer;
            return TechLevel.Ultra;
        }

        /// <summary>The era without the player's override: the material table, else the price guess.</summary>
        public static TechLevel DefaultStuffEra(ThingDef stuff) =>
            StuffTable.TryGetValue(stuff.defName, out var era) ? era : GuessStuffEra(stuff);

        public static TechLevel StuffEra(ThingDef stuff)
        {
            if (Settings.stuffEraOverrides.TryGetValue(stuff.defName, out var era))
                return era;
            return DefaultStuffEra(stuff);
        }

        /// <summary>FR-011. Items not made from stuff are always allowed here.</summary>
        public static bool StuffAllowed(ThingDef stuff, TechLevel era) => stuff == null || StuffEra(stuff) <= era;

        private static HashSet<ThingDef> humanlikeLeathers;

        /// <summary>
        /// Leather of a humanlike race, modded races included. Never used for replacement gear,
        /// in any era (PRD decision 17, FR-011). Races don't change after load, so built once.
        /// </summary>
        public static bool IsHumanlikeLeather(ThingDef stuff) => stuff != null && HumanlikeLeathers().Contains(stuff);

        /// <summary>
        /// Leathers only humanlike races give. A leather an animal also gives (lizardskin, which a
        /// Big and Small race shares with lizards) is ordinary leather and stays allowed.
        /// </summary>
        public static HashSet<ThingDef> HumanlikeLeathers()
        {
            if (humanlikeLeathers != null)
                return humanlikeLeathers;
            var races = DefDatabase<ThingDef>.AllDefsListForReading.Where(d => d.race?.leatherDef != null).ToList();
            humanlikeLeathers = new HashSet<ThingDef>(races.Where(d => d.race.Humanlike).Select(d => d.race.leatherDef));
            // Animals only: Anomaly's gorehulk isn't humanlike but gives human leather.
            humanlikeLeathers.ExceptWith(races.Where(d => d.race.Animal).Select(d => d.race.leatherDef));
            return humanlikeLeathers;
        }

        /// <summary>Stuff in no material-table list, for the settings window.</summary>
        public static List<ThingDef> UnknownStuffs()
        {
            unknownStuffs ??= DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => d.IsStuff && !InMaterialTable(d))
                .OrderBy(d => d.label ?? d.defName)
                .ToList();
            return unknownStuffs;
        }
    }
}
