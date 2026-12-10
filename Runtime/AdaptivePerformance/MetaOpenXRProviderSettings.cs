using UnityEngine.AdaptivePerformance;

namespace UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Adaptive Performance settings for the Meta OpenXR provider.
    /// </summary>
    [System.Serializable]
    [AdaptivePerformanceConfigurationData("Meta OpenXR", k_SettingsKey)]
    class MetaOpenXRProviderSettings : IAdaptivePerformanceSettings
    {
        internal const string k_SettingsKey = "com.unity.xr.meta-openxr.adaptiveperformance.provider_settings";

#if !UNITY_EDITOR
        static MetaOpenXRProviderSettings s_RuntimeInstance;
#endif

        protected override void Awake()
        {
            base.Awake();
#if !UNITY_EDITOR
            s_RuntimeInstance = this;
#endif
        }

        internal static MetaOpenXRProviderSettings GetSettings()
        {
#if UNITY_EDITOR
            UnityEditor.EditorBuildSettings.TryGetConfigObject<MetaOpenXRProviderSettings>(k_SettingsKey, out var settings);
            return settings;
#else
            return s_RuntimeInstance;
#endif
        }
    }
}
