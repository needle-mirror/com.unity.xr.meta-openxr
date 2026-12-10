using System.Collections.Generic;
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Google.Android;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.Scripting;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.AdaptivePerformance.Editor;
#endif

namespace UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Loads the Meta OpenXR Adaptive Performance subsystem: the Android subsystem with the Meta Quest OpenXR runtime's
    /// frame metrics added.
    /// </summary>
    /// <remarks>
    /// Doesn't derive from <see cref="GoogleAndroidProviderLoader"/>: Adaptive Performance finds a provider's loader
    /// asset by type, subclasses included, so a subclass would be taken for the Android provider's loader.
    /// </remarks>
#if UNITY_EDITOR
    [AdaptivePerformanceSupportedBuildTarget(BuildTargetGroup.Android)]
#endif
    [Preserve]
    class MetaOpenXRProviderLoader : AdaptivePerformanceLoaderHelper
    {
#if UNITY_ANDROID
        static readonly List<AdaptivePerformanceSubsystemDescriptor> s_Descriptors = new();

        MetaOpenXRAdaptivePerformanceSubsystem subsystem => GetLoadedSubsystem<MetaOpenXRAdaptivePerformanceSubsystem>();
#endif

        /// <summary>
        /// Whether the Meta OpenXR Adaptive Performance subsystem exists.
        /// </summary>
        public override bool Initialized
        {
            get
            {
#if UNITY_ANDROID
                return subsystem != null;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Whether the Meta OpenXR Adaptive Performance subsystem is running.
        /// </summary>
        public override bool Running
        {
            get
            {
#if UNITY_ANDROID
                return subsystem != null && subsystem.running;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Returns the Meta OpenXR Adaptive Performance subsystem.
        /// </summary>
        /// <returns>The subsystem, or null if it doesn't exist.</returns>
        public override ISubsystem GetDefaultSubsystem()
        {
#if UNITY_ANDROID
            return subsystem;
#else
            return null;
#endif
        }

        /// <summary>
        /// Returns the Meta OpenXR provider's settings.
        /// </summary>
        /// <returns>The Meta OpenXR provider's settings.</returns>
        public override IAdaptivePerformanceSettings GetSettings()
        {
            return MetaOpenXRProviderSettings.GetSettings();
        }

        /// <summary>
        /// Creates the Meta OpenXR Adaptive Performance subsystem.
        /// </summary>
        /// <returns>True if the subsystem was created, false otherwise.</returns>
        public override bool Initialize()
        {
#if UNITY_ANDROID
            CreateSubsystem<AdaptivePerformanceSubsystemDescriptor, MetaOpenXRAdaptivePerformanceSubsystem>(s_Descriptors, MetaOpenXRAdaptivePerformanceSubsystem.k_SubsystemId);
            if (subsystem == null)
            {
                Debug.LogError("Unable to start the Meta OpenXR Adaptive Performance subsystem.");
                return false;
            }

            return true;
#else
            return false;
#endif
        }

        /// <summary>
        /// Starts the subsystem.
        /// </summary>
        /// <returns>True on Android, false otherwise.</returns>
        public override bool Start()
        {
#if UNITY_ANDROID
            StartSubsystem<MetaOpenXRAdaptivePerformanceSubsystem>();
            return true;
#else
            return false;
#endif
        }

        /// <summary>
        /// Stops the subsystem.
        /// </summary>
        /// <returns>True on Android, false otherwise.</returns>
        public override bool Stop()
        {
#if UNITY_ANDROID
            StopSubsystem<MetaOpenXRAdaptivePerformanceSubsystem>();
            return true;
#else
            return false;
#endif
        }

        /// <summary>
        /// Destroys the subsystem.
        /// </summary>
        /// <returns>True if the subsystem was destroyed, false otherwise.</returns>
        public override bool Deinitialize()
        {
#if UNITY_ANDROID
            DestroySubsystem<MetaOpenXRAdaptivePerformanceSubsystem>();
            return base.Deinitialize();
#else
            return false;
#endif
        }
    }
}
