using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Downgrade
{
    /// <summary>
    /// Options → Mod Settings → Downgrade (contracts/ui-contract.md "Settings window"). One scroll view,
    /// eight sections in contract order. Long lists draw only the rows in view. Every change applies at
    /// once; the game saves the settings when the window closes.
    /// </summary>
    [StaticConstructorOnStartup] // holds a Texture2D field; the icon itself is loaded on first draw
    public static class SettingsWindow
    {
        private const float RowH = 26f;
        private const float Gap = 6f;
        private const float HeaderH = 34f;
        private const float SectionGap = 30f;
        private const float SearchW = 260f;
        private const float EraButtonW = 130f;
        private const float CostW = 70f;

        private static Vector2 scroll;
        private static float viewHeight = 2000f;
        private static Rect visible;

        private static string traitSearch = "";
        private static string itemSearch = "";
        private static string stuffSearch = "";
        private static string drugSearch = "";
        private static bool traitsOnlyTicked;
        private static readonly Dictionary<string, string> costBuffers = new Dictionary<string, string>();

        private static List<TraitRow> traitRows;

        private static DowngradeSettings Settings => DowngradeMod.Settings;

        private class TraitRow
        {
            public string key;
            public string label;
        }

        public static void Draw(Rect inRect)
        {
            var view = new Rect(0f, 0f, inRect.width - 16f, viewHeight);
            visible = new Rect(0f, scroll.y, view.width, inRect.height);
            Widgets.BeginScrollView(inRect, ref scroll, view);
            float y = 0f;

            WhoCanBeRerolled(view.width, ref y);
            WhatGetsRerolled(view.width, ref y);
            LeftoverBudget(view.width, ref y);
            TraitWhitelist(view.width, ref y);
            Compatibility(view.width, ref y);
            UnlabeledItems(view.width, ref y);
            UnknownMaterials(view.width, ref y);
            CombatDrugsSection(view.width, ref y);
            ResetAll(view.width, ref y);

            viewHeight = y + Gap;
            Widgets.EndScrollView();
        }

        // ---------- Section 1 ----------

        private static void WhoCanBeRerolled(float w, ref float y)
        {
            Header("Downgrade.Settings.Who", w, ref y);
            Check("Downgrade.Settings.Who.Hostile", ref Settings.allowHostile, w, ref y);
            Check("Downgrade.Settings.Who.Visitors", ref Settings.allowVisitors, w, ref y);
            Check("Downgrade.Settings.Who.Traders", ref Settings.allowTraders, w, ref y);
            Check("Downgrade.Settings.Who.Prisoners", ref Settings.allowPrisoners, w, ref y);
            Check("Downgrade.Settings.Who.Colonists", ref Settings.allowColonists, w, ref y);
            Check("Downgrade.Settings.Who.Bosses", ref Settings.allowNamedBosses, w, ref y);
        }

        // ---------- What gets rerolled (PRD decision 23, FR-028) ----------

        private static void WhatGetsRerolled(float w, ref float y)
        {
            Header("Downgrade.Settings.What", w, ref y);
            Check("Downgrade.Settings.What.Implants", ref Settings.rerollImplants, w, ref y);
            Check("Downgrade.Settings.What.Drugs", ref Settings.removeCombatDrugs, w, ref y);
        }

        // ---------- Section 2 ----------

        private static void LeftoverBudget(float w, ref float y)
        {
            Header("Downgrade.Settings.Budget", w, ref y);

            var row = NextRow(w, ref y);
            var (label, control) = Split(row, 0.45f);
            Widgets.Label(label, "Downgrade.Settings.QualityCap".Translate());
            TooltipHandler.TipRegion(label, "Downgrade.Settings.QualityCap.Tip".Translate());
            string current = Settings.qualityCapAuto
                ? "Downgrade.Settings.QualityCap.Auto".Translate().Resolve()
                : Settings.qualityCap.GetLabel().CapitalizeFirst();
            if (Widgets.ButtonText(control, current))
            {
                var options = new List<FloatMenuOption>
                {
                    new FloatMenuOption("Downgrade.Settings.QualityCap.Auto".Translate(), () => Settings.qualityCapAuto = true),
                };
                foreach (QualityCategory q in Enum.GetValues(typeof(QualityCategory)))
                {
                    if (q < QualityCategory.Normal)
                        continue;
                    var chosen = q;
                    options.Add(new FloatMenuOption(q.GetLabel().CapitalizeFirst(), () =>
                    {
                        Settings.qualityCapAuto = false;
                        Settings.qualityCap = chosen;
                    }));
                }
                Find.WindowStack.Add(new FloatMenu(options));
            }

            row = NextRow(w, ref y);
            (label, control) = Split(row, 0.45f);
            int ceiling = DowngradeDefOf.Downgrade_Tuning.maxTraitsCeiling;
            Widgets.Label(label, "Downgrade.Settings.MaxTraits".Translate(Settings.maxTraitsAdded));
            TooltipHandler.TipRegion(label, "Downgrade.Settings.MaxTraits.Tip".Translate());
            float v = Widgets.HorizontalSlider(control, Settings.maxTraitsAdded, 0f, ceiling, true, null, "0", ceiling.ToString(), 1f);
            Settings.maxTraitsAdded = Mathf.Clamp(Mathf.RoundToInt(v), 0, ceiling);
        }

        // ---------- Section 3 ----------

        private static List<TraitRow> TraitRows()
        {
            if (traitRows != null)
                return traitRows;
            traitRows = new List<TraitRow>();
            foreach (var def in DefDatabase<TraitDef>.AllDefsListForReading)
            {
                if (def.degreeDatas == null)
                    continue;
                foreach (var d in def.degreeDatas)
                {
                    string label = d.label.NullOrEmpty() ? def.defName : d.label.CapitalizeFirst();
                    traitRows.Add(new TraitRow { key = DowngradeSettings.TraitKey(def, d.degree), label = label });
                }
            }
            traitRows.SortBy(r => r.label);
            return traitRows;
        }

        private static void TraitWhitelist(float w, ref float y)
        {
            Header("Downgrade.Settings.Traits", w, ref y);
            Note("Downgrade.Settings.Traits.Note".Translate(), w, ref y);

            var row = NextRow(w, ref y);
            traitSearch = Search(row, traitSearch);
            var onlyTicked = new Rect(row.x + 70f + SearchW + 16f, row.y, 220f, row.height);
            LeftCheckbox(onlyTicked, "Downgrade.Settings.Traits.OnlyTicked".Translate(), ref traitsOnlyTicked);
            var reset = new Rect(row.xMax - 200f, row.y, 200f, row.height);
            if (Widgets.ButtonText(reset, "Downgrade.Settings.Traits.Reset".Translate()))
            {
                Settings.ResetTraitCosts();
                costBuffers.Clear();
            }

            ColumnHeaders("Downgrade.Settings.Traits.Column".Translate(), "Downgrade.Settings.Traits.Cost".Translate(), w, ref y);

            int index = 0;
            foreach (var r in TraitRows())
            {
                Settings.traitCosts.TryGetValue(r.key, out var entry);
                bool enabled = entry?.enabled ?? false;
                if (!Matches(r.label, traitSearch) || (traitsOnlyTicked && !enabled))
                    continue;
                row = NextRow(w, ref y);
                if (!InView(row))
                {
                    index++;
                    continue;
                }
                RowBackground(row, index++);

                bool was = enabled;
                var checkPos = new Vector2(row.x + 4f, row.y + (row.height - 24f) / 2f);
                Widgets.Checkbox(checkPos, ref enabled);
                var labelRect = new Rect(checkPos.x + 32f, row.y, row.width - CostW - 48f, row.height);
                if (!enabled)
                    GUI.color = DimText;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(labelRect, r.label);
                Text.Anchor = TextAnchor.UpperLeft;
                // Only the checkbox toggles: a click on a name while scrolling a long list mustn't tick it.
                if (enabled != was)
                {
                    entry ??= NewTraitEntry(r.key);
                    entry.enabled = enabled;
                }

                var costRect = new Rect(row.xMax - CostW - 8f, row.y + 2f, CostW, row.height - 4f);
                int cost = entry?.cost ?? 0;
                int before = cost;
                if (!costBuffers.TryGetValue(r.key, out var buffer))
                    buffer = cost.ToString();
                Widgets.TextFieldNumeric(costRect, ref cost, ref buffer, 0f, 1000000f);
                GUI.color = Color.white;
                costBuffers[r.key] = buffer;
                if (cost != before)
                {
                    // First edit creates the entry, unticked until the player ticks it (T056).
                    entry ??= NewTraitEntry(r.key, enabled: false);
                    entry.cost = cost;
                }
            }
            if (index == 0)
                Note("Downgrade.Settings.None".Translate(), w, ref y);
        }

        private static TraitCostEntry NewTraitEntry(string key, bool enabled = true)
        {
            var entry = new TraitCostEntry { enabled = enabled, cost = 0 };
            Settings.traitCosts[key] = entry;
            return entry;
        }

        // ---------- Section 4 ----------

        private static void Compatibility(float w, ref float y)
        {
            if (!CompatERP.Active && !CompatIO.Active)
                return;
            Header("Downgrade.Settings.Compat", w, ref y);
            if (CompatERP.Active)
                Check("Downgrade.Settings.Compat.EliteRaid", ref Settings.rerollEliteRaidBionics, w, ref y,
                    disabledNote: Settings.rerollImplants ? null : "Downgrade.Settings.Compat.EliteRaid.Off");
            if (CompatIO.Active)
                Check("Downgrade.Settings.Compat.Jewelry", ref Settings.eraCheckJewelry, w, ref y);
        }

        // ---------- Sections 5 and 6 ----------

        private static void UnlabeledItems(float w, ref float y)
        {
            Header("Downgrade.Settings.Unlabeled", w, ref y);
            Note("Downgrade.Settings.Unlabeled.Note".Translate(), w, ref y);
            var row = NextRow(w, ref y);
            itemSearch = Search(row, itemSearch);
            // PRD decision 18: empty search = unlabeled items plus anything already changed; a search
            // looks through every weapon and apparel item.
            var items = itemSearch.NullOrEmpty()
                ? Eras.AllGearItems().Where(d => d.techLevel == TechLevel.Undefined || Settings.itemEraOverrides.ContainsKey(d.defName)).ToList()
                : Eras.AllGearItems();
            EraList(items, itemSearch, Settings.itemEraOverrides, Eras.DefaultEra,
                "Downgrade.Settings.Unlabeled.Column".Translate(), w, ref y);
        }

        private static void UnknownMaterials(float w, ref float y)
        {
            Header("Downgrade.Settings.Unknown", w, ref y);
            Note("Downgrade.Settings.Unknown.Note".Translate(), w, ref y);
            var row = NextRow(w, ref y);
            stuffSearch = Search(row, stuffSearch);
            EraList(Eras.UnknownStuffs(), stuffSearch, Settings.stuffEraOverrides, Eras.DefaultStuffEra,
                "Downgrade.Settings.Unknown.Column".Translate(), w, ref y);
        }

        private static void EraList(List<ThingDef> defs, string search, Dictionary<string, TechLevel> overrides,
            Func<ThingDef, TechLevel> defaultEra, string column, float w, ref float y)
        {
            if (defs.Count == 0)
            {
                Note("Downgrade.Settings.None".Translate(), w, ref y);
                return;
            }
            ColumnHeaders(column, "Downgrade.Settings.EraColumn".Translate(), w, ref y);
            int index = 0;
            foreach (var def in defs)
            {
                string label = (def.label ?? def.defName).CapitalizeFirst();
                if (!Matches(label, search) && !Matches(def.defName, search))
                    continue;
                var row = NextRow(w, ref y);
                if (!InView(row))
                {
                    index++;
                    continue;
                }
                RowBackground(row, index++);

                var (labelRect, _) = Split(row, 0.6f);
                labelRect.x += 36f;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(labelRect, label);
                Text.Anchor = TextAnchor.UpperLeft;
                TooltipHandler.TipRegion(labelRect, def.defName + (def.modContentPack != null ? " (" + def.modContentPack.Name + ")" : ""));

                var dflt = defaultEra(def);
                var current = overrides.TryGetValue(def.defName, out var o) ? o : dflt;
                var button = new Rect(row.xMax - EraButtonW - 8f, row.y + 1f, EraButtonW, row.height - 2f);
                if (Widgets.ButtonText(button, Eras.Label(current)))
                {
                    var options = new List<FloatMenuOption>();
                    foreach (var era in Eras.OfferedEras)
                    {
                        var chosen = era;
                        string text = Eras.Label(era);
                        if (era == dflt)
                            text += " " + "Downgrade.Settings.Default".Translate();
                        options.Add(new FloatMenuOption(text, () =>
                        {
                            if (chosen == dflt)
                                overrides.Remove(def.defName);
                            else
                                overrides[def.defName] = chosen;
                            GearPools.Invalidate();
                        }));
                    }
                    Find.WindowStack.Add(new FloatMenu(options));
                }
            }
        }

        // ---------- Section 7 ----------

        private static void CombatDrugsSection(float w, ref float y)
        {
            Header("Downgrade.Settings.Drugs", w, ref y);
            Note("Downgrade.Settings.Drugs.Note".Translate(), w, ref y);
            // FR-028: with drug removal off the list is shown greyed out and can't be changed; the
            // player's per-drug choices stay as they are for when it's turned back on.
            bool locked = !Settings.removeCombatDrugs;
            if (locked)
                Note("Downgrade.Settings.Drugs.Off".Translate(), w, ref y);
            var row = NextRow(w, ref y);
            drugSearch = Search(row, drugSearch);
            ColumnHeaders("Downgrade.Settings.Drugs.Column".Translate(), "Downgrade.Settings.EraColumn".Translate(), w, ref y);

            int index = 0;
            foreach (var drug in CombatDrugs.AllDrugs())
            {
                string label = (drug.label ?? drug.defName).CapitalizeFirst();
                if (!Matches(label, drugSearch) && !Matches(drug.defName, drugSearch))
                    continue;
                row = NextRow(w, ref y);
                if (!InView(row))
                {
                    index++;
                    continue;
                }
                RowBackground(row, index++);

                bool auto = CombatDrugs.AutoDetect(drug);
                bool combat = CombatDrugs.IsCombatDrug(drug);
                bool changed = Settings.combatDrugOverrides.TryGetValue(drug.defName, out var forced) && forced != auto;

                bool now = combat;
                var checkPos = new Vector2(row.x + 4f, row.y + (row.height - 24f) / 2f);
                Widgets.Checkbox(checkPos, ref now, disabled: locked);
                var labelRect = new Rect(checkPos.x + 32f, row.y, row.width - EraButtonW - 48f, row.height);
                if (!now || locked)
                    GUI.color = DimText;
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(labelRect, label);
                GUI.color = Color.white;
                if (changed)
                {
                    float lw = Text.CalcSize(label).x;
                    GUI.color = Color.gray;
                    Widgets.Label(new Rect(labelRect.x + lw + 8f, row.y, 120f, row.height), "Downgrade.Settings.Drugs.Changed".Translate());
                    GUI.color = Color.white;
                }
                Text.Anchor = TextAnchor.UpperLeft;
                TooltipHandler.TipRegion(labelRect, drug.defName);

                Text.Anchor = TextAnchor.MiddleRight;
                Widgets.Label(new Rect(row.xMax - EraButtonW - 8f, row.y, EraButtonW, row.height), Eras.Label(Eras.EffectiveEra(drug)));
                Text.Anchor = TextAnchor.UpperLeft;
                if (now != combat && !locked)
                {
                    if (now == auto)
                        Settings.combatDrugOverrides.Remove(drug.defName);
                    else
                        Settings.combatDrugOverrides[drug.defName] = now;
                    CombatDrugs.Invalidate();
                    GearPools.Invalidate();
                }
            }
        }

        // ---------- Section 8 ----------

        private static void ResetAll(float w, ref float y)
        {
            Header("Downgrade.Settings.Reset", w, ref y);
            var row = NextRow(w, ref y);
            var button = new Rect(row.x, row.y, 240f, row.height + 4f);
            y += 4f;
            if (Widgets.ButtonText(button, "Downgrade.Settings.Reset.Button".Translate()))
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "Downgrade.Settings.Reset.Confirm".Translate(),
                    () =>
                    {
                        Settings.ResetToDefaults();
                        costBuffers.Clear();
                        GearPools.Invalidate();
                    },
                    destructive: true));
            }
        }

        // ---------- Layout helpers ----------

        private static Rect NextRow(float w, ref float y)
        {
            var r = new Rect(0f, y, w, RowH);
            y += RowH + 2f;
            return r;
        }

        private static bool InView(Rect r) => r.yMax >= visible.y && r.y <= visible.yMax;

        private static readonly Color DimText = new Color(1f, 1f, 1f, 0.5f);

        /// <summary>Alternate shading plus a mouse-over highlight, so long lists read as rows.</summary>
        private static void RowBackground(Rect row, int index)
        {
            if (index % 2 == 0)
                Widgets.DrawLightHighlight(row);
            Widgets.DrawHighlightIfMouseover(row);
        }

        private static void ColumnHeaders(string left, string right, float w, ref float y)
        {
            var r = new Rect(0f, y, w, 22f);
            GUI.color = Color.gray;
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.LowerLeft;
            Widgets.Label(new Rect(r.x + 36f, r.y, r.width * 0.5f, r.height), left);
            Text.Anchor = TextAnchor.LowerRight;
            Widgets.Label(new Rect(r.xMax - 200f - 8f, r.y, 200f, r.height), right);
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;
            GUI.color = Color.white;
            y += r.height + 2f;
        }

        private static (Rect, Rect) Split(Rect row, float leftFraction)
        {
            float lw = row.width * leftFraction;
            return (new Rect(row.x, row.y, lw, row.height), new Rect(row.x + lw, row.y, row.width - lw, row.height));
        }

        private static Texture2D infoIcon;

        /// <summary>
        /// Section title with an info icon after it; hovering the icon or the title shows the section's
        /// explanation from "{key}.Info".
        /// </summary>
        private static void Header(string key, float w, ref float y)
        {
            // Breathing room between sections; none above the first.
            y += y > 0f ? SectionGap : Gap;
            string text = key.Translate();
            var r = new Rect(0f, y, w, HeaderH);
            Text.Font = GameFont.Medium;
            Widgets.Label(r, text);
            float textW = Text.CalcSize(text).x;
            Text.Font = GameFont.Small;

            infoIcon ??= ContentFinder<Texture2D>.Get("UI/Buttons/InfoButton");
            var icon = new Rect(textW + 8f, y + 5f, 20f, 20f);
            GUI.DrawTexture(icon, infoIcon);
            var hover = new Rect(0f, y, icon.xMax + 4f, HeaderH);
            Widgets.DrawHighlightIfMouseover(icon);
            TooltipHandler.TipRegion(hover, (key + ".Info").Translate());

            y += HeaderH;
            Widgets.DrawLineHorizontal(0f, y - 4f, w);
        }

        private static void Note(string text, float w, ref float y)
        {
            float h = Text.CalcHeight(text, w);
            GUI.color = Color.gray;
            Widgets.Label(new Rect(0f, y, w, h), text);
            GUI.color = Color.white;
            y += h + 2f;
        }

        /// <param name="disabledNote">When set, the option is greyed out and can't be changed, and this
        /// key's text is added to the tooltip to say why (FR-028).</param>
        private static void Check(string key, ref bool value, float w, ref float y, string disabledNote = null)
        {
            var row = NextRow(w, ref y);
            bool disabled = disabledNote != null;
            var hit = LeftCheckbox(new Rect(row.x, row.y, Mathf.Min(row.width, 520f), row.height), key.Translate(), ref value, disabled);
            string tip = (key + ".Tip").Translate();
            if (disabled)
                tip += "\n\n" + disabledNote.Translate();
            TooltipHandler.TipRegion(hit, tip);
        }

        /// <summary>Checkbox on the left, label after it, the whole thing clickable; same look as the lists.</summary>
        private static Rect LeftCheckbox(Rect rect, string label, ref bool value, bool disabled = false)
        {
            var pos = new Vector2(rect.x + 4f, rect.y + (rect.height - 24f) / 2f);
            Widgets.Checkbox(pos, ref value, disabled: disabled);
            var labelRect = new Rect(pos.x + 32f, rect.y, Text.CalcSize(label).x + 4f, rect.height);
            if (disabled)
                GUI.color = DimText;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(labelRect, label);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
            if (!disabled && Widgets.ButtonInvisible(labelRect))
                value = !value;
            var hit = new Rect(rect.x, rect.y, labelRect.xMax - rect.x, rect.height);
            Widgets.DrawHighlightIfMouseover(hit);
            return hit;
        }

        private static string Search(Rect row, string current)
        {
            var label = new Rect(row.x, row.y, 70f, row.height);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(label, "Downgrade.Settings.Search".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            return Widgets.TextField(new Rect(label.xMax, row.y, SearchW, row.height), current ?? "");
        }

        private static bool Matches(string text, string search) =>
            search.NullOrEmpty() || (text != null && text.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
    }
}
