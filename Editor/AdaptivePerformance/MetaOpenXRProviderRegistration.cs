using System;
using System.Reflection;
using UnityEditor.AdaptivePerformance.Editor.Metadata;
using UnityEngine;

namespace UnityEditor.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Lists the Meta OpenXR provider in the Adaptive Performance settings.
    /// </summary>
    /// <remarks>
    /// Works around AdaptivePerformancePackageMetadataStore.AddPluginPackage, which only registers a provider outside
    /// the built-in list when its cached list of installed providers is empty or already has it. Remove once the editors
    /// this package supports register such providers themselves.
    /// </remarks>
    static class MetaOpenXRProviderRegistration
    {
        const string k_AddPackageMethod = "InternalAddPluginPackage";

        // Runs after every script reload, which clears the provider registry.
        [InitializeOnLoadMethod]
        static void RegisterAdaptivePerformancePlugin()
        {
            try
            {
                // Only the exact private method, so a changed one is reported rather than called.
                var addPackage = typeof(AdaptivePerformancePackageMetadataStore).GetMethod(k_AddPackageMethod,
                    BindingFlags.NonPublic | BindingFlags.Static, null, new[] { typeof(IAdaptivePerformancePackage) }, null)
                    ?? throw new MissingMethodException(nameof(AdaptivePerformancePackageMetadataStore), k_AddPackageMethod);

                addPackage.Invoke(null, new object[] { new MetaOpenXRProviderMetadata() });
            }
            catch (Exception exception) when (exception is MissingMethodException or TargetInvocationException)
            {
                Debug.LogWarning("Couldn't list the Meta OpenXR provider in the Adaptive Performance settings.");
            }
        }
    }
}
