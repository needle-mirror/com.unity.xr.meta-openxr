using System;
using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEditor.AdaptivePerformance.Editor.Metadata;
using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Google.Android;
using UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance;

namespace UnityEditor.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Adds the Meta OpenXR provider's settings to the player's preloaded assets when the Meta OpenXR provider is
    /// enabled, and removes them after the build, like the Android provider's build step does for its own. Adaptive
    /// Performance doesn't start without the active provider's settings. Also keeps the Android provider's native
    /// libraries, which the Meta OpenXR subsystem calls into for thermal status and performance hints.
    /// </summary>
    class MetaOpenXRProviderBuildProcess : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        // After the Android provider's build step (0), which leaves its native libraries out when no Android provider
        // loader is assigned. Both steps set the same include-in-build delegates, so the later one wins, and steps with
        // the same order run in no fixed order.
        public int callbackOrder => 1;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            RemoveSettingsFromPreloadedAssets();

            var settings = SettingsForBuild();
            if (settings == null)
                return;

            KeepAndroidProviderNativeLibraries();
            AdaptivePerformanceBuildUtils.AddCustomScalerToProviderSetting(settings);

            var assets = new List<UnityEngine.Object>(PlayerSettings.GetPreloadedAssets()) { settings };
            PlayerSettings.SetPreloadedAssets(assets.ToArray());
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
                return;

            RemoveSettingsFromPreloadedAssets();
        }

        /// <summary>
        /// Whether Android builds use the Meta OpenXR provider for Adaptive Performance.
        /// </summary>
        internal static bool IsMetaOpenXRProviderSelected()
        {
            var generalSettings = GeneralSettingsForBuild(out _);
            return generalSettings != null && IsMetaOpenXRProviderEnabled(generalSettings);
        }

        static MetaOpenXRProviderSettings SettingsForBuild()
        {
            var generalSettings = GeneralSettingsForBuild(out var profile);
            if (generalSettings == null || !IsMetaOpenXRProviderEnabled(generalSettings))
                return null;

            if (profile != null)
                return MetaSettingsIn(profile.GetComponent<BuildProfileProviderContainer>());

            EditorBuildSettings.TryGetConfigObject(MetaOpenXRProviderSettings.k_SettingsKey, out MetaOpenXRProviderSettings settings);
            return settings;
        }

        // The Adaptive Performance settings an Android build uses: the active build profile's when it has them, with
        // that profile, otherwise the project's, with no profile.
        static AdaptivePerformanceGeneralSettings GeneralSettingsForBuild(out BuildProfile profile)
        {
            profile = BuildProfile.GetActiveBuildProfile();
            var profileGeneralSettings = profile != null ? profile.GetComponent<AdaptivePerformanceGeneralSettings>() : null;
            if (profileGeneralSettings != null)
                return profileGeneralSettings;

            profile = null;
            return AdaptivePerformanceGeneralSettingsPerBuildTarget.AdaptivePerformanceGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
        }

        static bool IsMetaOpenXRProviderEnabled(AdaptivePerformanceGeneralSettings generalSettings)
        {
            var manager = generalSettings.Manager;
            if (manager == null || manager.loaders == null)
                return false;

            foreach (var loader in manager.loaders)
            {
                if (loader is MetaOpenXRProviderLoader)
                    return true;
            }

            return false;
        }

        // The Meta OpenXR provider's settings in a build profile, or null.
        static MetaOpenXRProviderSettings MetaSettingsIn(BuildProfileProviderContainer container)
        {
            if (container == null || container.adaptivePerformanceProviderSettings == null)
                return null;

            foreach (var settings in container.adaptivePerformanceProviderSettings)
            {
                if (settings is MetaOpenXRProviderSettings metaSettings)
                    return metaSettings;
            }

            return null;
        }

        // Includes the Android provider's native libraries in the build, as when the Android provider is selected.
        static void KeepAndroidProviderNativeLibraries()
        {
            foreach (var plugin in AndroidProviderNativeLibraries())
                plugin.SetIncludeInBuildDelegate(_ => true);
        }

        // The Android native plugins of the package that holds the Android provider, found from the provider's
        // assembly rather than a folder path. Searches all importers because GetImporters leaves out the ones already
        // excluded from the build.
        static List<PluginImporter> AndroidProviderNativeLibraries()
        {
            var libraries = new List<PluginImporter>();
            var package = PackageManager.PackageInfo.FindForAssembly(typeof(GoogleAndroidProviderLoader).Assembly);
            if (package == null)
                return libraries;

            var packageFolder = package.assetPath + "/";
            foreach (var plugin in PluginImporter.GetAllImporters())
            {
                if (plugin.isNativePlugin
                    && plugin.GetCompatibleWithPlatform(BuildTarget.Android)
                    && plugin.assetPath.StartsWith(packageFolder, StringComparison.Ordinal))
                {
                    libraries.Add(plugin);
                }
            }

            return libraries;
        }

        static void RemoveSettingsFromPreloadedAssets()
        {
            var assets = PlayerSettings.GetPreloadedAssets();
            if (assets == null)
                return;

            var kept = new List<UnityEngine.Object>(assets.Length);
            foreach (var asset in assets)
            {
                if (asset is not MetaOpenXRProviderSettings)
                    kept.Add(asset);
            }

            if (kept.Count < assets.Length)
                PlayerSettings.SetPreloadedAssets(kept.ToArray());
        }
    }
}
