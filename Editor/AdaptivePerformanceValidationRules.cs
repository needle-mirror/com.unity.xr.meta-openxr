#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using Unity.XR.CoreUtils.Editor;
using UnityEditor.PackageManager;

namespace UnityEditor.XR.OpenXR.Features.Meta
{
    /// <summary>
    /// Offers to install the Adaptive Performance Android package on Meta Quest when Adaptive Performance is enabled.
    /// The Meta OpenXR provider for Adaptive Performance only compiles with that package, and once it does, the
    /// provider is listed in the Adaptive Performance settings.
    /// </summary>
    static class AdaptivePerformanceValidationRules
    {
        const string k_Category = "Meta Quest Support";

        // Adaptive Performance's "Enable Adaptive Performance" setting adds this module, and removes it when it's off.
        const string k_AdaptivePerformanceModule = "com.unity.modules.adaptiveperformance";
        const string k_AndroidProviderPackage = "com.unity.adaptiveperformance.google.android";

        const string k_Message = "[Optional] Install the Adaptive Performance Android package to use the Meta OpenXR provider for Adaptive Performance, which scales performance with the Meta Quest runtime's frame metrics.";
        const string k_FixItMessage = "Install " + k_AndroidProviderPackage + ". Then select the Meta OpenXR provider for Android in the Adaptive Performance settings.";

        // The Project Validation window checks rules several times a frame, so package lookups are cached until
        // packages change.
#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static bool? s_AdaptivePerformanceModuleInstalled;

#if UNITY_6000_5_OR_NEWER
        [NoAutoStaticsCleanup]
#endif
        static bool? s_AndroidProviderPackageInstalled;

        [InitializeOnLoadMethod]
        static void AddAdaptivePerformanceValidationRules()
        {
            UnityEditor.PackageManager.Events.registeredPackages += _ =>
            {
                s_AdaptivePerformanceModuleInstalled = null;
                s_AndroidProviderPackageInstalled = null;
            };

            var rules = new[]
            {
                new BuildValidationRule
                {
                    Category = k_Category,
                    Message = k_Message,
                    IsRuleEnabled = IsAdaptivePerformanceEnabledForMetaQuest,
                    CheckPredicate = () => IsPackageInstalled(k_AndroidProviderPackage, ref s_AndroidProviderPackageInstalled),
                    FixItMessage = k_FixItMessage,
                    FixIt = () => Client.Add(k_AndroidProviderPackage),
                    Error = false
                }
            };
            BuildValidator.AddRules(BuildTargetGroup.Android, rules);
        }

        /// <summary>
        /// Whether the build is for Meta Quest and Adaptive Performance is enabled.
        /// </summary>
        static bool IsAdaptivePerformanceEnabledForMetaQuest()
        {
            // The window checks this several times a frame, so the cached module check goes first: the Meta Quest
            // check reads OpenXR and XR Management settings every time.
            return IsPackageInstalled(k_AdaptivePerformanceModule, ref s_AdaptivePerformanceModuleInstalled)
                && XRManagerEditorUtility.IsMetaQuestTheActiveBuildTarget();
        }

        static bool IsPackageInstalled(string packageName, ref bool? cachedResult)
        {
            cachedResult ??= UnityEditor.PackageManager.PackageInfo.FindForPackageName(packageName) != null;
            return cachedResult.Value;
        }
    }
}
