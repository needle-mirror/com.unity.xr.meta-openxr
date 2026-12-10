#if UNITY_ANDROID
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Google.Android;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.Scripting;

namespace UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// The Android subsystem, plus CPU and GPU utilization from the frame times the Meta Quest OpenXR runtime reports.
    /// Its own type keeps it apart from the Android provider's subsystem, because <see cref="MetaOpenXRProviderLoader"/>
    /// looks up the subsystems it loaded by exact type.
    /// </summary>
    [Preserve]
    sealed class MetaOpenXRAdaptivePerformanceSubsystem : GoogleAndroidAdaptivePerformanceSubsystem
    {
        internal const string k_SubsystemId = "MetaOpenXR";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void RegisterDescriptor()
        {
#if !UNITY_EDITOR
            AdaptivePerformanceSubsystemDescriptor.RegisterDescriptor(new AdaptivePerformanceSubsystemDescriptor.Cinfo
            {
                id = k_SubsystemId,
                providerType = typeof(MetaOpenXRAdaptivePerformanceProvider),
                subsystemTypeOverride = typeof(MetaOpenXRAdaptivePerformanceSubsystem),
            });
#endif
        }

        /// <summary>
        /// The Android provider, plus the Meta Quest OpenXR runtime's CPU and GPU utilization. On Meta Quest the
        /// Android CPU and GPU headroom APIs need API level 36, so without these Normal mode has no utilization to go
        /// on. Frame times still come from FrameTimingManager.
        /// </summary>
        [Preserve]
        sealed class MetaOpenXRAdaptivePerformanceProvider : GoogleAndroidAdaptivePerformanceSubsystemProvider
        {
            readonly MetaOpenXRFrameMetrics m_FrameMetrics = new();

            protected override bool TryInitialize()
            {
                // The Android provider only initializes when it has a feature to offer, which on Meta Quest it may not:
                // its thermal and performance hint setup can fail, and its CPU and GPU utilization need API level 36.
                // Declaring this provider's utilization first counts it.
                Capabilities |= Feature.CpuUtilization | Feature.GpuUtilization;
                if (!base.TryInitialize())
                    return false;

                // The Android provider's thermal setup replaces the capabilities.
                Capabilities |= Feature.CpuUtilization | Feature.GpuUtilization;
                return true;
            }

            public override PerformanceDataRecord Update()
            {
                var record = base.Update();

                // The Android provider keeps its headroom state in these capability bits and clears them on each
                // update when the Android headroom APIs are unavailable (below API 36), so set them after its update,
                // while readings last.
                if (m_FrameMetrics.AddTo(ref record, Time.realtimeSinceStartup))
                    Capabilities |= Feature.CpuUtilization | Feature.GpuUtilization;

                return record;
            }
        }
    }
}
#endif
