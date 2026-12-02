using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

[assembly: AssemblyVersion("1.0.0.0")]

namespace FovSlider
{
    [BepInPlugin(Guid, "FovSlider", "1.0.0")]
    public class FovSliderPlugin : BaseUnityPlugin
    {
        public const string Guid = "com.ryannlt.fovslider";

        private const float MinFov = 60f;
        private const float MaxFov = 150f;

        internal static ConfigEntry<float> ThirdPersonFov;

        private void Awake()
        {
            ThirdPersonFov = Config.Bind("Camera", "ThirdPersonFov", ThirdPersonFovPatch.GameThirdPersonFov,
                new ConfigDescription(
                    "Third person field of view in degrees. The game uses 102.5.",
                    new AcceptableValueRange<float>(MinFov, MaxFov)));
            ThirdPersonFov.SettingChanged += (sender, args) => ThirdPersonFovPatch.Reapply();

            Harmony.CreateAndPatchAll(typeof(FovSliderPlugin).Assembly, Guid);
            Logger.LogInfo($"Ready, third person FOV {ThirdPersonFov.Value}");
        }
    }
}
