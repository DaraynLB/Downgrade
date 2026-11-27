using Verse;

namespace Downgrade
{
    /// <summary>Elite Raid Plus. Detected by mod name (open check C3: its packageId isn't confirmed yet).</summary>
    public static class CompatERP
    {
        public static bool Active => Mod != null;

        public static ModContentPack Mod { get; private set; }

        public static void Detect()
        {
            Mod = ModDetect.FindByName("Elite Raid");
        }

        /// <summary>
        /// An Elite Raid Plus elite: carries any hediff that the Elite Raid Plus mod defines. Its buffs
        /// are hediffs with no source item, so they're never rerollable implants anyway (T047).
        /// </summary>
        public static bool IsElite(Pawn p)
        {
            if (!Active)
                return false;
            var hediffs = p.health?.hediffSet?.hediffs;
            if (hediffs == null)
                return false;
            for (int i = 0; i < hediffs.Count; i++)
            {
                if (hediffs[i].def.modContentPack == Mod)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// FR-024: true when an elite's implants must be left alone ("Reroll bionics added by Elite Raid
        /// Plus" off). Open check C3 fallback: Elite Raid Plus doesn't mark which bionics it added, so
        /// with the setting off every implant on an elite is kept.
        /// </summary>
        public static bool KeepImplants(Pawn p) => !DowngradeMod.Settings.rerollEliteRaidBionics && IsElite(p);
    }

    /// <summary>Finds a running mod by a fragment of its name, for mods whose packageId isn't confirmed.</summary>
    internal static class ModDetect
    {
        public static ModContentPack FindByName(string fragment)
        {
            foreach (var mod in LoadedModManager.RunningModsListForReading)
            {
                if (mod.Name != null && mod.Name.IndexOf(fragment, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return mod;
            }
            return null;
        }
    }
}
