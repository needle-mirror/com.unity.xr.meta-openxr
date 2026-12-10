using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor.Metadata;
using UnityEngine;
using UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance;

namespace UnityEditor.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Lists the Meta OpenXR provider in the Adaptive Performance settings for Android.
    /// </summary>
    class MetaOpenXRProviderMetadata : IAdaptivePerformancePackage
    {
        class PackageMetadata : IAdaptivePerformancePackageMetadata
        {
            public string packageName => "Unity OpenXR Meta";
            public string packageId => "com.unity.xr.meta-openxr";
            public string settingsType => typeof(MetaOpenXRProviderSettings).FullName;
            public string licenseURL => "https://docs.unity3d.com/Packages/com.unity.xr.meta-openxr@latest?subfolder=/license/LICENSE.html";
            public List<IAdaptivePerformanceLoaderMetadata> loaderMetadata => s_LoaderMetadata;

            static readonly List<IAdaptivePerformanceLoaderMetadata> s_LoaderMetadata = new() { new LoaderMetadata() };
        }

        class LoaderMetadata : IAdaptivePerformanceLoaderMetadata
        {
            public string loaderName => "Meta OpenXR Provider";
            public string loaderType => "UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance.MetaOpenXRProviderLoader";
            public List<BuildTargetGroup> supportedBuildTargets => s_SupportedBuildTargets;

            // After the Android provider (0), so the Android provider stays the default for Android.
            public int priority => 1;

            static readonly List<BuildTargetGroup> s_SupportedBuildTargets = new() { BuildTargetGroup.Android };
        }

        static readonly IAdaptivePerformancePackageMetadata s_Metadata = new PackageMetadata();

        public IAdaptivePerformancePackageMetadata metadata => s_Metadata;

        // Uses the Android provider package's defaults.
        public bool PopulateNewSettingsInstance(ScriptableObject obj)
        {
            if (obj is not MetaOpenXRProviderSettings settings)
                return false;

            settings.logging = false;
            settings.statsLoggingFrequencyInFrames = 50;
            settings.automaticPerformanceMode = true;
            EditorUtility.SetDirty(settings);
            return true;
        }
    }
}
