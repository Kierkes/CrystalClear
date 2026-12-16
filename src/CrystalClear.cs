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
        #region Mod Initialization

        internal static string ModDir { get; private set; }
        internal static ILog Logger { get; private set; }
        internal static ModSettings Settings { get; private set; }
        private static bool _initialized = false;

        public static void Init(string directory, string settingsJSON)
        {
            ModDir = directory;

            try
            {
                Settings = JsonConvert.DeserializeObject<ModSettings>(settingsJSON) ?? new ModSettings();
                Logger = HBS.Logging.Logger.GetLogger("CrystalClear", Settings.Debug ? LogLevel.Debug : LogLevel.Log);
                Logger.LogDebug("Debug logging enabled.");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "ca.gnivler.BattleTech.CrystalClear");
            _initialized = true;
        }

        public static void FinishedLoading()
        {
            try
            {
                PatchTextureOverrides();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                _initialized = false;
            }

            if (_initialized)
                Logger.LogDebug("Initialized successfully.");
            else
                Logger.LogError("Failed to initialize.");
        }

        private static void PatchTextureOverrides()
        {
            int id = Shader.PropertyToID("_MainTex");
            var type = AccessTools.Inner(typeof(BTPostProcess), "Uniforms");
            if (Settings.Grunge == SettingState.OFF)
            {
                Logger.LogDebug("Patching UI grunge...");
                AccessTools.Field(type, "_GrungeTex").SetValue(null, id);
            }
            if (Settings.Scanlines == SettingState.OFF)
            {
                Logger.LogDebug("Patching UI scanlines...");
                AccessTools.Field(type, "_ScanlineTex").SetValue(null, id);
            }
            if (Settings.Dithering == SettingState.OFF)
            {
                Logger.LogDebug("Patching dithering...");
                AccessTools.Field(type, "_DitheringTex").SetValue(null, 0);
            }
        }

        #endregion

        #region Lighting & Rendering

        [HarmonyPatch(typeof(AmbientOcclusionComponent), "active", MethodType.Getter)]
        public static class AmbientOcclusionComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.AmbientOcclusion)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(BloomComponent), "active", MethodType.Getter)]
        public static class BloomComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Bloom)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(EyeAdaptationComponent), "active", MethodType.Getter)]
        public static class EyeAdaptationComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.EyeAdaptation)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(PostProcessingContext), "isHdr", MethodType.Getter)]
        public static class PostProcessingContext_isHdr
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.HDR)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(ScreenSpaceShadowsComponent), "active", MethodType.Getter)]
        public static class ScreenSpaceShadowsComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Shadows)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        #endregion

        #region Anti-Aliasing

        [HarmonyPatch(typeof(FxaaComponent), "active", MethodType.Getter)]
        public static class FxaaComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Fxaa)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(TaaComponent), "active", MethodType.Getter)]
        public static class TaaComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Taa)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        #endregion

        #region Post-Processing

        [HarmonyPatch(typeof(ChromaticAberrationComponent), "active", MethodType.Getter)]
        public static class ChromaticAberrationComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.ChromaticAberration)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(ColorGradingComponent), "active", MethodType.Getter)]
        public static class ColorGradingComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.ColorGrading)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(DepthOfFieldComponent), "active", MethodType.Getter)]
        public static class DepthOfFieldComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.DepthOfField)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(DitheringComponent), "active", MethodType.Getter)]
        public static class DitheringComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Dithering)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GrainComponent), "active", MethodType.Getter)]
        public static class GrainComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Grain)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(MotionBlurComponent), "active", MethodType.Getter)]
        public static class MotionBlurComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.MotionBlur)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(VignetteComponent), "active", MethodType.Getter)]
        public static class VignetteComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Vignette)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        #endregion

        #region UI & Combat

        [HarmonyPatch(typeof(TurnEventNotification), "ShowTeamNotification")]
        public class TurnEventNotification_ShowTeamNotification
        {
            public static void Postfix(ref List<Graphic> ___graphicList)
            {
                if (!(Settings.TurnBanner == SettingState.OFF))
                    return;
                Logger.LogDebug("Patching turn banner...");
                ___graphicList.Find(x => x.name == "tt_barFill").gameObject.SetActive(false);
            }
        }

        [HarmonyPatch(typeof(BTPostProcess), "OnEnable", MethodType.Normal)]
        public static class BTPostProcess_OnEnable
        {
            public static void Postfix(ref float ___uiBloomIntensity)
            {
                if (!(Settings.UIBloom == SettingState.OFF))
                    return;
                Logger.LogDebug("Patching UI bloom...");
                ___uiBloomIntensity = 0.0f;
            }
        }

        [HarmonyPatch(typeof(MenuCamera), "OnEnable", MethodType.Normal)]
        public static class MenuCamera_OnEnable
        {
            [HarmonyPostfix]
            public static void Postfix(ref float ___uiBloomIntensity)
            {
                if (!(Settings.UIBloom == SettingState.OFF))
                    return;
                Logger.LogDebug("Patching menu bloom...");
                ___uiBloomIntensity = 0.0f;
            }
        }

        #endregion

        #region Weather & Environment

        [HarmonyPatch(typeof(WeatherController), "SetWeather")]
        public static class WeatherController_SetWeather
        {
            public static void Postfix(WeatherController __instance)
            {
                try
                {
                    if (__instance.currentWeatherVFX == null)
                        return;

                    string[] disabledEffects = [];
                    var transforms = __instance.currentWeatherVFX.GetComponentsInChildren<Transform>().Where(x => x != null).Where(x => !string.IsNullOrEmpty(x.name));
                    if (Settings.DustStorms == SettingState.OFF)
                        DisableComponent("dust");
                    if (Settings.Mist == SettingState.OFF)
                        DisableComponent("mist");
                    if (Settings.Pollen == SettingState.OFF)
                        DisableComponent("pollen");
                    if (Settings.Rain == SettingState.OFF)
                        DisableComponent("rain");

                    void DisableComponent(string name)
                    {
                        disabledEffects.Append(name);
                        foreach (Component transform in transforms)
                            transform.gameObject.SetActive(false);
                    }

                    if (disabledEffects.Length > 0)
                        Logger.LogDebug($"Patched weather effects: {string.Join(", ", disabledEffects)}");
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex);
                }
            }
        }

        [HarmonyPatch(typeof(FogComponent), "active", MethodType.Getter)]
        public static class FogComponent_active
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                switch (Settings.Fog)
                {
                    case SettingState.ON:
                        __result = true;
                        break;
                    case SettingState.OFF:
                        __result = false;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        #endregion
    }
}