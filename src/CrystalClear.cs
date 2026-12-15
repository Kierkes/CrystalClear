using BattleTech.Rendering;
using BattleTech.Rendering.Mood;
using BattleTech.UI;
using HBS.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.UI;

namespace CrystalClear
{
    public class CrystalClear
    {
        internal static Harmony harmony;
        internal static string ModDir { get; private set; }
        internal static ILog Logger { get; private set; }
        internal static ModSettings Settings { get; private set; }

        public static void Init(string directory, string settingsJSON)
        {
            ModDir = directory;
            Logger = HBS.Logging.Logger.GetLogger("CrystalClear", LogLevel.Debug);

            Logger.Log("Startup");
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "ca.gnivler.BattleTech.CrystalClear");
            try
            {
                Settings = JsonConvert.DeserializeObject<ModSettings>(settingsJSON);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }
            int id = Shader.PropertyToID("_MainTex");
            var type = AccessTools.Inner(typeof(BTPostProcess), "Uniforms");
            if (Settings.Grunge == "OFF")
            {
                Logger.Log("Patching UI grunge");
                AccessTools.Field(type, "_GrungeTex").SetValue(null, id);
            }
            if (Settings.Scanlines == "OFF")
            {
                Logger.Log("Patching UI scanlines");
                AccessTools.Field(type, "_ScanlineTex").SetValue(null, id);
            }
            if (Settings.Dithering == "OFF")
            {
                Logger.Log("Patching dithering");
                AccessTools.Field(type, "_DitheringTex").SetValue(null, 0);
            }
        }

        [HarmonyPatch(typeof(TurnEventNotification), "ShowTeamNotification")]
        public class TurnEventNotification_ShowTeamNotification_Patch
        {
            public static void Postfix(ref List<Graphic> ___graphicList)
            {
                if (!(Settings.TurnBanner == "OFF"))
                    return;
                ___graphicList.Find(x => x.name == "tt_barFill").gameObject.SetActive(false);
            }
        }

        [HarmonyPatch(typeof(WeatherController), "SetWeather")]
        public static class WeatherController_SetWeather_Patch
        {
            public static void Postfix(WeatherController __instance)
            {
                try
                {
                    if (__instance.currentWeatherVFX == null)
                        return;
                    var transforms = __instance.currentWeatherVFX.GetComponentsInChildren<Transform>().Where<Transform>(x => x != null).Where<Transform>(x => !string.IsNullOrEmpty(x.name));
                    if (Settings.Rain == "OFF")
                    {
                        Logger.Log("Patching rain");
                        DisableComponent("rain");
                    }
                    if (Settings.Pollen == "OFF")
                    {
                        Logger.Log("Patching pollen");
                        DisableComponent("pollen");
                    }
                    if (Settings.Mist == "OFF")
                    {
                        Logger.Log("Patching mist");
                        DisableComponent("mist");
                    }
                    if (Settings.DustStorms == "OFF")
                    {
                        Logger.Log("Patching dust");
                        DisableComponent("dust");
                    }

                    void DisableComponent(string name)
                    {
                        name = name.ToLower();
                        foreach (Component transform in transforms)
                            transform.gameObject.SetActive(false);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex);
                }
            }
        }

        [HarmonyPatch(typeof(BTPostProcess), "OnEnable", MethodType.Normal)]
        public static class BTPostProcess_OnEnable_Patch
        {
            public static void Postfix(ref float ___uiBloomIntensity)
            {
                if (!(Settings.UIBloom == "OFF"))
                    return;
                Logger.Log("Patching UI bloom");
                ___uiBloomIntensity = 0.0f;
            }
        }

        [HarmonyPatch(typeof(MenuCamera), "OnEnable", MethodType.Normal)]
        public static class MenuCamera_OnEnable_Patch
        {
            public static void Postfix(ref float ___uiBloomIntensity)
            {
                if (!(Settings.UIBloom == "OFF"))
                    return;
                Logger.Log("Patching menu bloom");
                ___uiBloomIntensity = 0.0f;
            }
        }

        [HarmonyPatch(typeof(DitheringComponent), "active", MethodType.Getter)]
        public static class DitheringComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Dithering)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(MotionBlurComponent), "active", MethodType.Getter)]
        public static class MotionBlurComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.MotionBlur)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GrainComponent), "active", MethodType.Getter)]
        public static class GrainComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Grain)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(VignetteComponent), "active", MethodType.Getter)]
        public static class VignetteComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Vignette)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(BloomComponent), "active", MethodType.Getter)]
        public static class BloomComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Bloom)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(ScreenSpaceShadowsComponent), "active", MethodType.Getter)]
        public static class ScreenSpaceShadowsComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Shadows)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(ChromaticAberrationComponent), "active", MethodType.Getter)]
        public static class ChromaticAberrationComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.ChromaticAberration)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(EyeAdaptationComponent), "active", MethodType.Getter)]
        public static class EyeAdaptationComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.EyeAdaptation)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(FogComponent), "active", MethodType.Getter)]
        public static class FogComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Fog)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(ColorGradingComponent), "active", MethodType.Getter)]
        public static class ColorGradingComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.ColorGrading)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(AmbientOcclusionComponent), "active", MethodType.Getter)]
        public static class AmbientOcclusionComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.AmbientOcclusion)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(TaaComponent), "active", MethodType.Getter)]
        public static class TaaComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Taa)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(DepthOfFieldComponent), "active", MethodType.Getter)]
        public static class DepthOfFieldComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.DepthOfField)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(FxaaComponent), "active", MethodType.Getter)]
        public static class FxaaComponent_active_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Fxaa)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(PostProcessingContext), "isHdr", MethodType.Getter)]
        public static class PostProcessingContext_isHdr_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.HDR)
                {
                    case "ON":
                        __result = true;
                        break;
                    case "OFF":
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }
    }
}