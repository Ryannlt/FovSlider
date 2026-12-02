using System;
using System.Linq;
using HarmonyLib;
using HoldfastGame;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FovSlider
{
    [HarmonyPatch]
    internal static class ThirdPersonSettingsRow
    {
        private const string HeadingName = "FovSlider Third Person Camera";
        private const string RowName = "FovSlider Third Person FOV";
        private const string HeadingText = "Third Person Camera";
        private const string LabelText = "Third Person FOV";
        private const string LocalizeTypeName = "Localize";
        private const string ValueFormat = "F2";

        private static HarperSettingsOption _row;
        private static UISlider _slider;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(HarperGameSettings), "HookUIElementsEvents")]
        private static void AddToGameSettings(HarperGameSettings __instance)
        {
            try
            {
                Build(__instance);
            }
            catch (Exception e)
            {
                FovSliderPlugin.Log.LogError($"Could not add the Third Person Camera settings: {e}");
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIOptionsPanel), nameof(UIOptionsPanel._OnEnable))]
        private static void JoinNavigation(UIOptionsPanel __instance)
        {
            try
            {
                RegisterNavigation(__instance);
            }
            catch (Exception e)
            {
                FovSliderPlugin.Log.LogError($"Could not add the settings row to navigation: {e}");
            }
        }

        internal static void Refresh()
        {
            if (_slider == null)
            {
                return;
            }

            ShowValue(FovSliderPlugin.ThirdPersonFov.Value);
        }

        private static void Build(HarperGameSettings settings)
        {
            if (!TryFindSource(settings, out var sourceRow, out var sourceCategory) || IsBuilt(sourceRow))
            {
                return;
            }

            var parent = sourceRow.transform.parent;
            var index = sourceCategory.Options.Max(o => o.transform.GetSiblingIndex()) + 1;
            var heading = CloneHeading(sourceCategory, parent, index);
            _row = CloneRow(sourceRow, parent, index + 1);
            heading.Options = new[] { _row };
            settings.Categories = settings.Categories.Append(heading).ToArray();
            FovSliderPlugin.Log.LogInfo("Added Third Person Camera to the Game settings");
        }

        private static bool TryFindSource(HarperGameSettings settings, out HarperSettingsOption row, out HarperOptionsCategory category)
        {
            var sourceRow = settings.CameraFOV.GetComponentInParent<HarperSettingsOption>();
            row = sourceRow;
            category = settings.Categories.FirstOrDefault(c => c.Options.Contains(sourceRow));
            if (row != null && category != null && category.transform.parent == row.transform.parent)
            {
                return true;
            }

            FovSliderPlugin.Log.LogWarning("The first person FOV row was not where expected, settings row skipped");
            return false;
        }

        private static bool IsBuilt(HarperSettingsOption sourceRow)
        {
            return sourceRow.transform.parent.Find(RowName) != null;
        }

        private static HarperOptionsCategory CloneHeading(HarperOptionsCategory source, Transform parent, int index)
        {
            var heading = Object.Instantiate(source, parent);
            heading.name = HeadingName;
            heading.transform.SetSiblingIndex(index);
            RemoveLocalization(heading.gameObject);
            heading.Label.text = HeadingText;
            heading.PriorityObjects = new GameObject[0];
            heading.ShowCategoryToggleDropdown = null;
            heading.gameObject.SetActive(true);
            return heading;
        }

        private static HarperSettingsOption CloneRow(HarperSettingsOption source, Transform parent, int index)
        {
            var row = Object.Instantiate(source, parent);
            row.name = RowName;
            row.transform.SetSiblingIndex(index);
            RemoveLocalization(row.gameObject);
            row.Label.text = LabelText;
            _slider = row.GetComponentInChildren<UISlider>(true);
            ConfigureSlider();
            row.gameObject.SetActive(true);
            return row;
        }

        private static void ConfigureSlider()
        {
            _slider.SetSliderProperties(FovSliderPlugin.MinFov, FovSliderPlugin.MaxFov);
            _slider.SliderRef.onValueChanged = new Slider.SliderEvent();
            _slider.SliderRef.onValueChanged.AddListener(OnSliderMoved);
            ShowValue(FovSliderPlugin.ThirdPersonFov.Value);
        }

        private static void OnSliderMoved(float value)
        {
            FovSliderPlugin.ThirdPersonFov.Value = value;
            _slider.SetSliderLabel(value.ToString(ValueFormat));
        }

        private static void ShowValue(float value)
        {
            _slider.SliderRef.SetValueWithoutNotify(value);
            _slider.SetSliderLabel(value.ToString(ValueFormat));
        }

        private static void RemoveLocalization(GameObject root)
        {
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component.GetType().Name == LocalizeTypeName)
                {
                    Object.DestroyImmediate(component);
                }
            }
        }

        private static void RegisterNavigation(UIOptionsPanel panel)
        {
            if (_row == null || !_row.transform.IsChildOf(panel.transform))
            {
                return;
            }

            var list = panel.AutoScrollableViewUtil;
            var item = _row.GetComponentInChildren<UIAutoScrollableListItem>(true);
            if (item == null || list.GetFirstActiveSelectable == null)
            {
                return;
            }

            list.AddScrollableItem(item);
            list.ReSortSelectableList();
            list.AutomaticallyUpdateNavigationalReferences(true);
        }
    }
}
