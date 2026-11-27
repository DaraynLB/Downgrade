using System;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace Downgrade
{
    /// <summary>Itemization Overhaul – Core. Runtime-detected only; no compile-time reference (Principle II).</summary>
    public static class CompatIO
    {
        public const string PackageId = "astryl.ItemizationOverhaulCore";

        public static bool Active { get; private set; }

        private static Type compAffixesType;
        private static PropertyInfo isApexProp;

        public static void Detect()
        {
            Active = ModsConfig.IsActive(PackageId);
            if (!Active)
                return;
            // Research R7 (revised 2026-11-27): IO flags Relics on its own comp. IsApex = relic tier or a
            // unique identity; faction relics always set the relic tier too.
            compAffixesType = GenTypes.GetTypeInAnyAssembly("LootAffixes.CompAffixes");
            isApexProp = compAffixesType?.GetProperty("IsApex", BindingFlags.Public | BindingFlags.Instance);
            if (isApexProp == null || isApexProp.PropertyType != typeof(bool))
            {
                isApexProp = null;
                DLog.CompatDisabled("IO relics", "LootAffixes.CompAffixes.IsApex not found; relics are recognized by Legendary quality only");
            }
        }

        /// <summary>
        /// Relic or Apex item. Reads IO's own flag, because items without a quality (rings, amulets)
        /// never report IO's Relic tier as Legendary quality. Falls back to the quality check.
        /// </summary>
        public static bool IsRelic(Thing t)
        {
            if (!Active)
                return false;
            if (isApexProp != null && t is ThingWithComps twc)
            {
                var comps = twc.AllComps;
                for (int i = 0; i < comps.Count; i++)
                {
                    if (compAffixesType.IsInstanceOfType(comps[i]))
                        return (bool)isApexProp.GetValue(comps[i]);
                }
            }
            return t.TryGetQuality(out var q) && q >= QualityCategory.Legendary;
        }

        /// <summary>
        /// Jewelry or charm (open check C4 fallback): apparel carrying a mod extension named
        /// JewelryExtension, or filed in a thing category whose defName mentions Jewelry or Charm.
        /// The extension is matched by type name, so there is no reference to the module.
        /// </summary>
        public static bool IsJewelry(Thing t)
        {
            var def = t.def;
            if (!def.IsApparel)
                return false;
            if (def.modExtensions != null && def.modExtensions.Any(e => e.GetType().Name == "JewelryExtension"))
                return true;
            return def.thingCategories != null && def.thingCategories.Any(c =>
                c.defName.IndexOf("Jewelry", StringComparison.OrdinalIgnoreCase) >= 0 ||
                c.defName.IndexOf("Charm", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// True when an item must be left alone even if it's above the era (spec Edge Cases: skip rules
        /// win over the era check). Only with Itemization Overhaul loaded, since that's when the
        /// jewelry setting is offered.
        /// </summary>
        public static bool IsSkipped(Thing t) =>
            Active && (IsRelic(t) || (!DowngradeMod.Settings.eraCheckJewelry && IsJewelry(t)));
    }
}
