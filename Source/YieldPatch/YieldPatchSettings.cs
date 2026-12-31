using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace YieldPatch;

/// <summary>
///     Definition of the settings for the mod
/// </summary>
internal class YieldPatchSettings : ModSettings
{

    public const float BaseValue = 1f;
    public float MaxYieldMultiplier = 100f;
    public float MaxMassMultiplier = 100f;
    public float MinimumMassMultiplier = 0.01f;
    public float SmallIncreaseStep = 0.1f;
    public float LargeIncreaseStep = 1f;
    public float BulkDecreaseRatio = 0.9f;

    private string maxYieldBuffer = string.Empty;
    private string maxMassBuffer = string.Empty;
    private string minimumMassBuffer = string.Empty;
    private string smallStepBuffer = string.Empty;
    private string largeStepBuffer = string.Empty;
    private string decreaseRatioBuffer = string.Empty;
    private static Vector2 scrollPosition = Vector2.zero;
    private readonly Dictionary<string, string> modifiedThingsValueBuffers = new();
    private readonly Dictionary<string, string> modifiedMassValueBuffers = new();

    public Dictionary<string, float> ModifiedMass = new();
    public Dictionary<string, float> ModifiedThings = new();
    public float UraniumMultiplier = 1f;
    private List<string> modifiedMassKeys;
    private List<float> modifiedMassValues;

    private List<string> modifiedThingsKeys;
    private List<float> modifiedThingsValues;

    /// <summary>
    ///     Saving and loading the values
    /// </summary>
    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Collections.Look(ref ModifiedThings, "modifiedThings", LookMode.Value, LookMode.Value,
            ref modifiedThingsKeys, ref modifiedThingsValues);
        Scribe_Collections.Look(ref ModifiedMass, "modifiedMass", LookMode.Value, LookMode.Value,
            ref modifiedMassKeys, ref modifiedMassValues);
        Scribe_Values.Look(ref MaxYieldMultiplier, "maxYieldMultiplier", 100f);
        Scribe_Values.Look(ref MaxMassMultiplier, "maxMassMultiplier", 100f);
        Scribe_Values.Look(ref MinimumMassMultiplier, "minimumMassMultiplier", 0.01f);
        Scribe_Values.Look(ref SmallIncreaseStep, "smallIncreaseStep", 0.1f);
        Scribe_Values.Look(ref LargeIncreaseStep, "largeIncreaseStep", 1f);
        Scribe_Values.Look(ref BulkDecreaseRatio, "bulkDecreaseRatio", 0.9f);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            MaxYieldMultiplier = Mathf.Clamp(MaxYieldMultiplier, 1f, 10000f);
            MaxMassMultiplier = Mathf.Clamp(MaxMassMultiplier, 1f, 10000f);
            MinimumMassMultiplier = Mathf.Clamp(MinimumMassMultiplier, 0.0001f, MaxMassMultiplier);
            SmallIncreaseStep = Mathf.Clamp(SmallIncreaseStep, 0.01f, 1000f);
            LargeIncreaseStep = Mathf.Clamp(LargeIncreaseStep, 0.01f, 1000f);
            BulkDecreaseRatio = Mathf.Clamp(BulkDecreaseRatio, 0f, 0.99f);
        }
    }

    private static float DrawMultiplierRow(
        Rect rowRect,
        string key,
        float value,
        float minimum,
        float maximum,
        string label,
        Dictionary<string, string> valueBuffers)
    {
        const float inputWidth = 82f;
        const float spacing = 8f;

        var sliderRect = new Rect(rowRect.x, rowRect.y, rowRect.width - inputWidth - spacing, rowRect.height);
        var inputRect = new Rect(rowRect.xMax - inputWidth, rowRect.y, inputWidth, rowRect.height);

        var previousValue = value;
        value = Widgets.HorizontalSlider(sliderRect, value, minimum, maximum, false, label, null, null, 0.01f);

        if (!valueBuffers.TryGetValue(key, out var buffer) || !Mathf.Approximately(previousValue, value))
        {
            buffer = value.ToString("0.##");
        }

        Widgets.TextFieldNumeric<float>(inputRect, ref value, ref buffer, minimum, maximum);
        valueBuffers[key] = buffer;
        return value;
    }

    private static void DrawNumericOption(
        Listing_Standard listing,
        string label,
        ref float value,
        ref string buffer,
        float minimum,
        float maximum)
    {
        listing.Label(label + ": " + value.ToString("0.####"));
        Rect row = listing.GetRect(30f);
        const float inputWidth = 90f;
        const float gap = 8f;
        Rect sliderRect = new Rect(row.x, row.y, row.width - inputWidth - gap, row.height);
        Rect inputRect = new Rect(row.xMax - inputWidth, row.y, inputWidth, row.height);

        float previous = value;
        value = Widgets.HorizontalSlider(sliderRect, value, minimum, maximum, roundTo: 0.01f);
        if (!Mathf.Approximately(value, previous))
            buffer = value.ToString("0.####");
        if (string.IsNullOrEmpty(buffer))
            buffer = value.ToString("0.####");

        Widgets.TextFieldNumeric<float>(inputRect, ref value, ref buffer, minimum, maximum);
        value = Mathf.Clamp(value, minimum, maximum);
    }

    private static void UpdateValueBuffers(
        Dictionary<string, float> values,
        Dictionary<string, string> valueBuffers)
    {
        foreach (var pair in values)
        {
            valueBuffers[pair.Key] = pair.Value.ToString("0.##");
        }
    }

    public void DoSettingsWindowContents(Rect inRect)
    {
        var keys = ModifiedThings.Keys.ToList();
        keys.Reverse();
        var rect = new Rect(inRect.x, inRect.y, inRect.width, inRect.height);
        var rect2 = new Rect(0f, 0f, inRect.width - 30f, 760 + ((ModifiedThings.Count + ModifiedMass.Count) * 60));
        Widgets.BeginScrollView(rect, ref scrollPosition, rect2);
        var listingStandard = new Listing_Standard();
        listingStandard.Begin(rect2);
        listingStandard.Label("OY_TuningLimits".Translate());
        DrawNumericOption(listingStandard, "OY_MaxYieldMultiplier".Translate(), ref MaxYieldMultiplier,
            ref maxYieldBuffer, 1f, 10000f);
        DrawNumericOption(listingStandard, "OY_MaxMassMultiplier".Translate(), ref MaxMassMultiplier,
            ref maxMassBuffer, 1f, 10000f);
        DrawNumericOption(listingStandard, "OY_MinimumMassMultiplier".Translate(), ref MinimumMassMultiplier,
            ref minimumMassBuffer, 0.0001f, Math.Min(1f, MaxMassMultiplier));
        DrawNumericOption(listingStandard, "OY_SmallIncreaseStep".Translate(), ref SmallIncreaseStep,
            ref smallStepBuffer, 0.01f, 1000f);
        DrawNumericOption(listingStandard, "OY_LargeIncreaseStep".Translate(), ref LargeIncreaseStep,
            ref largeStepBuffer, 0.01f, 1000f);
        DrawNumericOption(listingStandard, "OY_BulkDecreaseRatio".Translate(BulkDecreaseRatio * 100f),
            ref BulkDecreaseRatio, ref decreaseRatioBuffer, 0f, 0.99f);
        listingStandard.GapLine();
        listingStandard.Label("OYTitleOne".Translate());
        listingStandard.Label("OYTitleTwo".Translate());
        listingStandard.Label("OYTitleThree".Translate());
        listingStandard.Label("OYNumericInputHelp".Translate());
        listingStandard.Gap();
        if (listingStandard.ButtonTextLabeled("OYResetLabel".Translate(), "Reset".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedThings[keys[num]] = BaseValue;
            }

            UpdateValueBuffers(ModifiedThings, modifiedThingsValueBuffers);
        }

        var increaseRect = listingStandard.GetRect(35f);
        var increaseLabelWidth = increaseRect.width - 160f;
        Widgets.Label(new Rect(increaseRect.x, increaseRect.y, increaseLabelWidth, increaseRect.height),
            "OYIncreaseByTenLabel".Translate());
        if (Widgets.ButtonText(new Rect(increaseRect.x + increaseLabelWidth, increaseRect.y, 75f, increaseRect.height),
                "OYIncreaseByTen".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedThings[keys[num]] = Math.Min(MaxYieldMultiplier, ModifiedThings[keys[num]] + SmallIncreaseStep);
            }

            UpdateValueBuffers(ModifiedThings, modifiedThingsValueBuffers);
        }

        if (Widgets.ButtonText(new Rect(increaseRect.x + increaseLabelWidth + 80f, increaseRect.y, 75f, increaseRect.height),
                "OYIncreaseByHundred".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedThings[keys[num]] = Math.Min(MaxYieldMultiplier, ModifiedThings[keys[num]] + LargeIncreaseStep);
            }

            UpdateValueBuffers(ModifiedThings, modifiedThingsValueBuffers);
        }

        var decreaseRect = listingStandard.GetRect(35f);
        var decreaseLabelWidth = decreaseRect.width - 160f;
        Widgets.Label(new Rect(decreaseRect.x, decreaseRect.y, decreaseLabelWidth, decreaseRect.height),
            "OYDecreaseByTenLabel".Translate());
        if (Widgets.ButtonText(new Rect(decreaseRect.x + decreaseLabelWidth, decreaseRect.y, 75f, decreaseRect.height),
                "OYDecreaseByTen".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedThings[keys[num]] = Math.Max(0f, ModifiedThings[keys[num]] * BulkDecreaseRatio);
            }

            UpdateValueBuffers(ModifiedThings, modifiedThingsValueBuffers);
        }

        if (Widgets.ButtonText(new Rect(decreaseRect.x + decreaseLabelWidth + 80f, decreaseRect.y, 75f, decreaseRect.height),
                "OYDecreaseByHundred".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedThings[keys[num]] = 0f;
            }

            UpdateValueBuffers(ModifiedThings, modifiedThingsValueBuffers);
        }

        for (var num = keys.Count - 1; num >= 0; num--)
        {
            var thing = DefDatabase<ThingDef>.GetNamed(keys[num]);
            ModifiedThings[keys[num]] = DrawMultiplierRow(
                listingStandard.GetRect(35f),
                keys[num],
                ModifiedThings[keys[num]],
                0f,
                MaxYieldMultiplier,
                $"{thing.label.CapitalizeFirst()}: {Math.Round(thing.building.mineableYield * ModifiedThings[keys[num]], 0)}",
                modifiedThingsValueBuffers);
        }

        listingStandard.GapLine();
        listingStandard.Label("OYTitleFour".Translate());

        listingStandard.Gap();
        keys = ModifiedMass.Keys.ToList();
        keys.Reverse();
        if (listingStandard.ButtonTextLabeled("OYResetLabel".Translate(), "Reset".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedMass[keys[num]] = BaseValue;
            }

            UpdateValueBuffers(ModifiedMass, modifiedMassValueBuffers);
        }

        increaseRect = listingStandard.GetRect(35f);
        increaseLabelWidth = increaseRect.width - 160f;
        Widgets.Label(new Rect(increaseRect.x, increaseRect.y, increaseLabelWidth, increaseRect.height),
            "OYIncreaseByTenLabel".Translate());
        if (Widgets.ButtonText(new Rect(increaseRect.x + increaseLabelWidth, increaseRect.y, 75f, increaseRect.height),
                "OYIncreaseByTen".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedMass[keys[num]] = Math.Min(MaxMassMultiplier, ModifiedMass[keys[num]] + SmallIncreaseStep);
            }

            UpdateValueBuffers(ModifiedMass, modifiedMassValueBuffers);
        }

        if (Widgets.ButtonText(new Rect(increaseRect.x + increaseLabelWidth + 80f, increaseRect.y, 75f, increaseRect.height),
                "OYIncreaseByHundred".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedMass[keys[num]] = Math.Min(MaxMassMultiplier, ModifiedMass[keys[num]] + LargeIncreaseStep);
            }

            UpdateValueBuffers(ModifiedMass, modifiedMassValueBuffers);
        }

        decreaseRect = listingStandard.GetRect(35f);
        decreaseLabelWidth = decreaseRect.width - 160f;
        Widgets.Label(new Rect(decreaseRect.x, decreaseRect.y, decreaseLabelWidth, decreaseRect.height),
            "OYDecreaseByTenLabel".Translate());
        if (Widgets.ButtonText(new Rect(decreaseRect.x + decreaseLabelWidth, decreaseRect.y, 75f, decreaseRect.height),
                "OYDecreaseByTen".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedMass[keys[num]] = Math.Max(MinimumMassMultiplier, ModifiedMass[keys[num]] * BulkDecreaseRatio);
            }

            UpdateValueBuffers(ModifiedMass, modifiedMassValueBuffers);
        }

        if (Widgets.ButtonText(new Rect(decreaseRect.x + decreaseLabelWidth + 80f, decreaseRect.y, 75f, decreaseRect.height),
                "OYDecreaseByHundred".Translate()))
        {
            for (var num = keys.Count - 1; num >= 0; num--)
            {
                ModifiedMass[keys[num]] = MinimumMassMultiplier;
            }

            UpdateValueBuffers(ModifiedMass, modifiedMassValueBuffers);
        }

        for (var num = keys.Count - 1; num >= 0; num--)
        {
            var thing = DefDatabase<ThingDef>.GetNamed(keys[num]);
            ModifiedMass[keys[num]] = DrawMultiplierRow(
                listingStandard.GetRect(35f),
                keys[num],
                ModifiedMass[keys[num]],
                MinimumMassMultiplier,
                MaxMassMultiplier,
                $"{thing.label.CapitalizeFirst()}: {Math.Max(MinimumMassMultiplier / 10f, thing.BaseMass)}",
                modifiedMassValueBuffers);
        }

        if (YieldPatchMod.CurrentVersion != null)
        {
            listingStandard.Gap();
            GUI.contentColor = Color.gray;
            listingStandard.Label("OYModVersionLabel".Translate(YieldPatchMod.CurrentVersion));
            GUI.contentColor = Color.white;
        }

        listingStandard.End();
        Widgets.EndScrollView();
        Write();
    }
}
