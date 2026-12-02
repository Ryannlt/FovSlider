using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

[assembly: AssemblyVersion("1.0.1.0")]

namespace FovSlider
{
    [BepInPlugin(Guid, "FovSlider", "1.0.1")]
    public class FovSliderPlugin : BaseUnityPlugin
    {
        public const string Guid = "com.ryannlt.fovslider";

        internal const float MinFov = 60f;
        internal const float MaxFov = 150f;

        internal static ConfigEntry<float> ThirdPersonFov;
        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            ThirdPersonFov = Config.Bind("Camera", "ThirdPersonFov", ThirdPersonFovPatch.GameThirdPersonFov,
                new ConfigDescription(
                    "Third person field of view in degrees. The game uses 102.5.",
                    new AcceptableValueRange<float>(MinFov, MaxFov)));
            ThirdPersonFov.SettingChanged += (sender, args) => OnFovChanged();

            Harmony.CreateAndPatchAll(typeof(FovSliderPlugin).Assembly, Guid);
            Logger.LogInfo($"Ready, third person FOV {ThirdPersonFov.Value}");
        }

        private static void OnFovChanged()
        {
            ThirdPersonFovPatch.Reapply();
            ThirdPersonSettingsRow.Refresh();
        }
    }
}
