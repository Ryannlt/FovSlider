using HarmonyLib;
using HoldfastGame;

namespace FovSlider
{
    [HarmonyPatch(typeof(OwnerCameraManager), nameof(OwnerCameraManager.SetFOV))]
    internal static class ThirdPersonFovPatch
    {
        internal const float GameThirdPersonFov = 102.5f;

        private static void Prefix(OwnerCameraManager __instance, ref float fov)
        {
            if (fov != GameThirdPersonFov || !IsThirdPerson(__instance.ActiveCameraType))
            {
                return;
            }

            fov = FovSliderPlugin.ThirdPersonFov.Value;
        }

        internal static void Reapply()
        {
            var references = ClientComponentReferenceManager.ClientInstance;
            if (references == null || references.clientSpyglassManager.currentlyShowing)
            {
                return;
            }

            var cameraManager = references.ownerCameraManager;
            if (!IsThirdPerson(cameraManager.ActiveCameraType))
            {
                return;
            }

            cameraManager.SetFOV(GameThirdPersonFov, setNewDefaultFOV: true, readSteadyAimValue: true);
        }

        private static bool IsThirdPerson(CameraScriptType type)
        {
            return type == CameraScriptType.PlayerThirdPerson
                || type == CameraScriptType.MountedHorseThirdPerson
                || type == CameraScriptType.SmoothOrbitCamera;
        }
    }
}
