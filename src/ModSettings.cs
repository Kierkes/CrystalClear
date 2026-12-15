namespace CrystalClear
{
    public class ModSettings
    {
        public bool Debug = false;
        public SettingState Dithering;
        public SettingState Grain;
        public SettingState Vignette;
        public SettingState Bloom;
        public SettingState UIBloom;
        public SettingState Shadows;
        public SettingState ChromaticAberration;
        public SettingState EyeAdaptation;
        public SettingState Fog;
        public SettingState ColorGrading;
        public SettingState AmbientOcclusion;
        public SettingState Taa;
        public SettingState DepthOfField;
        public SettingState Fxaa;
        public SettingState HDR;
        public SettingState Grunge;
        public SettingState Scanlines;
        public SettingState MotionBlur;
        public SettingState TurnBanner;
        public SettingState DustStorms;
        public SettingState Pollen;
        public SettingState Rain;
        public SettingState Mist;
    }

    public enum SettingState
    {
        DEFAULT,
        OFF,
        ON
    }
}