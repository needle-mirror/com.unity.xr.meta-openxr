using Unity.XR.CoreUtils.Editor;

namespace UnityEditor.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Offers to enable Frame Timing Stats when Android builds use the Meta OpenXR provider for Adaptive Performance.
    /// The provider's CPU utilization falls back to Frame Timing Stats when the Meta Quest OpenXR runtime doesn't report
    /// the app's CPU time, and the Android provider's performance hints don't start without them.
    /// </summary>
    static class MetaOpenXRProviderValidationRules
    {
        const string k_Category = "Meta Quest Support";
        const string k_Message = "The Meta OpenXR provider for Adaptive Performance uses Frame Timing Stats for CPU utilization when the Meta Quest runtime doesn't report the app's CPU time, and for performance hints.";
        const string k_FixItMessage = "Enable Frame Timing Stats in Player Settings, in the active build profile if it overrides Player Settings.";

        [InitializeOnLoadMethod]
        static void AddValidationRules()
        {
            var rules = new[]
            {
                new BuildValidationRule
                {
                    Category = k_Category,
                    Message = k_Message,
                    IsRuleEnabled = MetaOpenXRProviderBuildProcess.IsMetaOpenXRProviderSelected,
                    CheckPredicate = () => PlayerSettings.enableFrameTimingStats,
                    FixItMessage = k_FixItMessage,
                    FixIt = () => PlayerSettings.enableFrameTimingStats = true,
                    Error = false
                }
            };
            BuildValidator.AddRules(BuildTargetGroup.Android, rules);
        }
    }
}
