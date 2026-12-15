// Decompiled with JetBrains decompiler
// Type: CrystalClear.CrystalClear
// Assembly: CrystalClear, Version=2.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 037AC53C-3D34-411D-BD47-F30029788768
// Assembly location: C:\Program Files (x86)\Steam\Steamapps\common\BattleTech\Mods\CrystalClear\CrystalClear.dll

using BattleTech.Rendering;
using BattleTech.Rendering.Mood;
using BattleTech.UI;
using Harmony;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.PostProcessing;
using UnityEngine.UI;

#nullable disable
namespace CrystalClear;

public static class CrystalClear
{
  private static Settings modSettings;

  public static void Init(string settingsJson)
  {
    CrystalClear.CrystalClear.Log((object) "Startup");
    HarmonyInstance.Create("ca.gnivler.BattleTech.CrystalClear").PatchAll(Assembly.GetExecutingAssembly());
    try
    {
      CrystalClear.CrystalClear.modSettings = JsonConvert.DeserializeObject<Settings>(settingsJson);
    }
    catch (Exception ex)
    {
      CrystalClear.CrystalClear.Log((object) ex);
    }
    int id = Shader.PropertyToID("_MainTex");
    System.Type type = AccessTools.Inner(typeof (BTPostProcess), "Uniforms");
    if (CrystalClear.CrystalClear.modSettings.Grunge == "OFF")
    {
      CrystalClear.CrystalClear.Log((object) "Patching UI grunge");
      AccessTools.Field(type, "_GrungeTex").SetValue((object) null, (object) id);
    }
    if (CrystalClear.CrystalClear.modSettings.Scanlines == "OFF")
    {
      CrystalClear.CrystalClear.Log((object) "Patching UI scanlines");
      AccessTools.Field(type, "_ScanlineTex").SetValue((object) null, (object) id);
    }
    if (!(CrystalClear.CrystalClear.modSettings.Dithering == "OFF"))
      return;
    CrystalClear.CrystalClear.Log((object) "Patching dithering");
    AccessTools.Field(type, "_DitheringTex").SetValue((object) null, (object) 0);
  }

  private static void Log(object input)
  {
  }

  [HarmonyPatch(typeof (TurnEventNotification), "ShowTeamNotification")]
  public class TurnEventNotification_ShowTeamNotification_Patch
  {
    public static void Postfix(ref List<Graphic> ___graphicList)
    {
      if (!(CrystalClear.CrystalClear.modSettings.TurnBanner == "OFF"))
        return;
      ___graphicList.Find((Predicate<Graphic>) (x => x.name == "tt_barFill")).gameObject.SetActive(false);
    }
  }

  [HarmonyPatch(typeof (WeatherController), "SetWeather")]
  public static class WeatherController_SetWeather_Patch
  {
    public static void Postfix(WeatherController __instance)
    {
      try
      {
        if ((UnityEngine.Object) __instance.currentWeatherVFX == (UnityEngine.Object) null)
          return;
        IEnumerable<Transform> transforms = ((IEnumerable<Transform>) __instance.currentWeatherVFX.GetComponentsInChildren<Transform>()).Where<Transform>((Func<Transform, bool>) (x => (UnityEngine.Object) x != (UnityEngine.Object) null)).Where<Transform>((Func<Transform, bool>) (x => !string.IsNullOrEmpty(x.name)));
        if (CrystalClear.CrystalClear.modSettings.Rain == "OFF")
        {
          CrystalClear.CrystalClear.Log((object) "Patching rain");
          DisableComponent("rain");
        }
        if (CrystalClear.CrystalClear.modSettings.Pollen == "OFF")
        {
          CrystalClear.CrystalClear.Log((object) "Patching pollen");
          DisableComponent("pollen");
        }
        if (CrystalClear.CrystalClear.modSettings.Mist == "OFF")
        {
          CrystalClear.CrystalClear.Log((object) "Patching mist");
          DisableComponent("mist");
        }
        if (!(CrystalClear.CrystalClear.modSettings.DustStorms == "OFF"))
          return;
        CrystalClear.CrystalClear.Log((object) "Patching dust");
        DisableComponent("dust");

        void DisableComponent(string name)
        {
          name = name.ToLower();
          foreach (Component transform in transforms)
            transform.gameObject.SetActive(false);
        }
      }
      catch (Exception ex)
      {
        CrystalClear.CrystalClear.Log((object) ex);
      }
    }
  }

  [HarmonyPatch(typeof (BTPostProcess), "OnEnable", MethodType.Normal)]
  public static class BTPostProcess_OnEnable_Patch
  {
    public static void Postfix(ref float ___uiBloomIntensity)
    {
      if (!(CrystalClear.CrystalClear.modSettings.UIBloom == "OFF"))
        return;
      CrystalClear.CrystalClear.Log((object) "Patching UI bloom");
      ___uiBloomIntensity = 0.0f;
    }
  }

  [HarmonyPatch(typeof (MenuCamera), "OnEnable", MethodType.Normal)]
  public static class MenuCamera_OnEnable_Patch
  {
    public static void Postfix(ref float ___uiBloomIntensity)
    {
      if (!(CrystalClear.CrystalClear.modSettings.UIBloom == "OFF"))
        return;
      CrystalClear.CrystalClear.Log((object) "Patching menu bloom");
      ___uiBloomIntensity = 0.0f;
    }
  }

  [HarmonyPatch(typeof (DitheringComponent), "active", MethodType.Getter)]
  public static class DitheringComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Dithering)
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

  [HarmonyPatch(typeof (MotionBlurComponent), "active", MethodType.Getter)]
  public static class MotionBlurComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.MotionBlur)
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

  [HarmonyPatch(typeof (GrainComponent), "active", MethodType.Getter)]
  public static class GrainComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Grain)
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

  [HarmonyPatch(typeof (VignetteComponent), "active", MethodType.Getter)]
  public static class VignetteComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Vignette)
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

  [HarmonyPatch(typeof (BloomComponent), "active", MethodType.Getter)]
  public static class BloomComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Bloom)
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

  [HarmonyPatch(typeof (ScreenSpaceShadowsComponent), "active", MethodType.Getter)]
  public static class ScreenSpaceShadowsComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Shadows)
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

  [HarmonyPatch(typeof (ChromaticAberrationComponent), "active", MethodType.Getter)]
  public static class ChromaticAberrationComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.ChromaticAberration)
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

  [HarmonyPatch(typeof (EyeAdaptationComponent), "active", MethodType.Getter)]
  public static class EyeAdaptationComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.EyeAdaptation)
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

  [HarmonyPatch(typeof (FogComponent), "active", MethodType.Getter)]
  public static class FogComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Fog)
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

  [HarmonyPatch(typeof (ColorGradingComponent), "active", MethodType.Getter)]
  public static class ColorGradingComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.ColorGrading)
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

  [HarmonyPatch(typeof (AmbientOcclusionComponent), "active", MethodType.Getter)]
  public static class AmbientOcclusionComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.AmbientOcclusion)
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

  [HarmonyPatch(typeof (TaaComponent), "active", MethodType.Getter)]
  public static class TaaComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Taa)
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

  [HarmonyPatch(typeof (DepthOfFieldComponent), "active", MethodType.Getter)]
  public static class DepthOfFieldComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.DepthOfField)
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

  [HarmonyPatch(typeof (FxaaComponent), "active", MethodType.Getter)]
  public static class FxaaComponent_active_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.Fxaa)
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

  [HarmonyPatch(typeof (PostProcessingContext), "isHdr", MethodType.Getter)]
  public static class PostProcessingContext_isHdr_Patch
  {
    public static bool Prefix(ref bool __result)
    {
      switch (CrystalClear.CrystalClear.modSettings.HDR)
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
