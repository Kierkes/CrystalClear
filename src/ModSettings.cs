namespace CrystalClear
{
    public class ModSettings
    {
        public bool Debug = false;

        #region Lighting & Rendering
        public SettingState AmbientOcclusion;
        public SettingState Bloom;
        public SettingState EyeAdaptation;
        public SettingState HDR;
        public SettingState Shadows;
        #endregion

        #region Anti-Aliasing
        public SettingState Fxaa;
        public SettingState Taa;
        #endregion

        #region Post-Processing
        public SettingState ChromaticAberration;
        public SettingState ColorGrading;
        public SettingState DepthOfField;
        public SettingState Dithering;
        public SettingState Grain;
        public SettingState MotionBlur;
        public SettingState Vignette;
        #endregion

        #region UI & Combat
        public SettingState Grunge;
        public SettingState Scanlines;
        public SettingState TurnBanner;
        public SettingState UIBloom;
        #endregion

        #region Weather Effects
        public SettingState DustStorms;
        public SettingState Fog;
        public SettingState Mist;
        public SettingState Pollen;
        public SettingState Rain;
        #endregion
    }

    public enum SettingState
    {
        DEFAULT,
        OFF,
        ON
    }
}