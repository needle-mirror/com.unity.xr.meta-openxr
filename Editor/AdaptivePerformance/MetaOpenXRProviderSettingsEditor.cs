using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance;

namespace UnityEditor.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    [CustomEditor(typeof(MetaOpenXRProviderSettings))]
    class MetaOpenXRProviderSettingsEditor : ProviderSettingsEditor
    {
        // Matches the Android provider, which the Meta OpenXR provider extends.
        protected override bool IsBoostAvailable => false;

        protected override bool IsAutoPerformanceModeAvailable => false;

        protected override bool IsAutoGameModeAvailable => true;

        protected override BuildTargetGroup CurrentTargetGroup => BuildTargetGroup.Android;

        public override string UnsupportedInfo => L10n.Tr("The Adaptive Performance Meta OpenXR provider is not supported on this platform.");

        protected override void DisplayTargetProviderSettings()
        {
            // The Android provider's width, which keeps the longer base setting labels from being cut off.
            EditorGUIUtility.labelWidth = 180;
            DisplayBaseRuntimeSettings();
            EditorGUILayout.Space();
            DisplayBaseDeveloperSettings();
        }

        public override void OnInspectorGUI()
        {
            DisplayProviderSettings();
        }
    }
}
