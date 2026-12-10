using System;
using System.Collections.Generic;
using UnityEngine.AdaptivePerformance.Provider;

namespace UnityEngine.XR.OpenXR.Features.Meta.AdaptivePerformance
{
    /// <summary>
    /// Reads the app's CPU and GPU frame times and the device's GPU utilization that the Meta Quest OpenXR runtime
    /// reports through XR_META_performance_metrics, and turns them into the CPU and GPU utilization that Adaptive
    /// Performance's Normal mode reads. When the runtime doesn't report the app's CPU time, it comes from
    /// FrameTimingManager instead.
    /// </summary>
    sealed class MetaOpenXRFrameMetrics
    {
        // Published as XR display stats by the OpenXR plugin's Meta Quest support: times in milliseconds,
        // utilization in percent.
        internal const string k_AppCpuTimeStat = "perfmetrics.appcputime";
        internal const string k_AppGpuTimeStat = "perfmetrics.appgputime";
        internal const string k_GpuUtilizationStat = "perfmetrics.gpuutil";

        // Normal mode turns quality up below 0.4 utilization, down at 0.7 and down faster at 0.9. A processor's share
        // of the frame interval is scaled so those fall at 80%, 95% and 105% of it: read as is, 80% would already
        // turn quality down.
        const float k_IncreaseBelow = 0.4f;
        const float k_DecreaseAt = 0.7f;
        const float k_FastDecreaseAt = 0.9f;
        internal const float k_IncreaseBelowShare = 0.8f;
        internal const float k_DecreaseAtShare = 0.95f;
        internal const float k_FastDecreaseAtShare = 1.05f;

        // Readings that stop changing for this long count as missing.
        internal const float k_StaleSeconds = 3f;

        readonly List<XRDisplaySubsystem> m_Displays = new();
        readonly FrameTiming[] m_FrameTimings = new FrameTiming[1];

        // The runtime's readings, to tell when they stop changing. The CPU time is -1 while it comes from FrameTimingManager.
        float m_CpuMilliseconds = -1f;
        float m_GpuMilliseconds = -1f;
        float m_GpuBusyPercent = -1f;
        float m_ChangedAt = float.NegativeInfinity;

        /// <summary>
        /// Adds the CPU and GPU utilization from the running XR display's readings to <paramref name="record"/>.
        /// </summary>
        /// <returns>False when no running display reports them.</returns>
        internal bool AddTo(ref PerformanceDataRecord record, float now)
        {
            SubsystemManager.GetSubsystems(m_Displays);
            foreach (var display in m_Displays)
            {
                if (!display.running)
                    continue;

                var cpuFromFrameTiming = !TryGetStat(display, k_AppCpuTimeStat, out var cpuMilliseconds);
                if (cpuFromFrameTiming)
                    cpuMilliseconds = FrameTimingCpuMilliseconds();

                if (!TryGetStat(display, k_AppGpuTimeStat, out var gpuMilliseconds))
                    gpuMilliseconds = -1f;

                if (!TryGetStat(display, k_GpuUtilizationStat, out var gpuBusyPercent))
                    gpuBusyPercent = -1f;

                if (!display.TryGetDisplayRefreshRate(out var refreshRate))
                    refreshRate = 0f;

                return AddTo(ref record, cpuMilliseconds, gpuMilliseconds, gpuBusyPercent, refreshRate, now, cpuFromFrameTiming);
            }

            return false;
        }

        // The CPU time Adaptive Performance itself uses: the busier of the main and render threads, which needs Frame
        // Timing Stats. -1 when there are no timings.
        float FrameTimingCpuMilliseconds()
        {
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, m_FrameTimings) < 1)
                return -1f;

            return (float)Math.Max(m_FrameTimings[0].cpuMainThreadFrameTime, m_FrameTimings[0].cpuRenderThreadFrameTime);
        }

        // Qualified because UnityEngine.XR, which encloses this namespace, has a deprecated XRStats of its own.
        static bool TryGetStat(XRDisplaySubsystem display, string tag, out float value) =>
            UnityEngine.XR.Provider.XRStats.TryGetStat(display, tag, out value);

        internal bool AddTo(ref PerformanceDataRecord record, float cpuMilliseconds, float gpuMilliseconds, float gpuBusyPercent, float refreshRate, float now, bool cpuFromFrameTiming = false)
        {
            // FrameTimingManager's CPU time changes every frame, so only the runtime's readings show when it stopped
            // reporting.
            var runtimeCpuMilliseconds = cpuFromFrameTiming ? -1f : cpuMilliseconds;
            if (runtimeCpuMilliseconds != m_CpuMilliseconds || gpuMilliseconds != m_GpuMilliseconds || gpuBusyPercent != m_GpuBusyPercent)
            {
                m_CpuMilliseconds = runtimeCpuMilliseconds;
                m_GpuMilliseconds = gpuMilliseconds;
                m_GpuBusyPercent = gpuBusyPercent;
                m_ChangedAt = now;
            }

            if (now - m_ChangedAt >= k_StaleSeconds || refreshRate <= 0f || cpuMilliseconds <= 0f || m_GpuMilliseconds <= 0f)
                return false;

            var cpu = cpuMilliseconds / 1000f;

            // The app's GPU time leaves out the compositor's and passthrough's work on the same GPU, so the frame's
            // GPU time is at least the share of the interval the GPU was busy.
            var gpu = m_GpuMilliseconds / 1000f;
            if (m_GpuBusyPercent > 0f)
                gpu = Math.Max(gpu, m_GpuBusyPercent / 100f / refreshRate);

            record.CpuUtilization = UtilizationForShare(cpu * refreshRate);
            record.GpuUtilization = UtilizationForShare(gpu * refreshRate);
            record.ChangeFlags |= Feature.CpuUtilization | Feature.GpuUtilization;
            return true;
        }

        /// <summary>
        /// Normal mode's utilization for a processor that needs <paramref name="share"/> of the frame interval.
        /// </summary>
        internal static float UtilizationForShare(float share)
        {
            if (share <= 0f)
                return 0f;

            if (share < k_IncreaseBelowShare)
                return k_IncreaseBelow * share / k_IncreaseBelowShare;

            if (share < k_DecreaseAtShare)
                return Mathf.Lerp(k_IncreaseBelow, k_DecreaseAt, (share - k_IncreaseBelowShare) / (k_DecreaseAtShare - k_IncreaseBelowShare));

            if (share < k_FastDecreaseAtShare)
                return Mathf.Lerp(k_DecreaseAt, k_FastDecreaseAt, (share - k_DecreaseAtShare) / (k_FastDecreaseAtShare - k_DecreaseAtShare));

            var over = k_FastDecreaseAt + (share - k_FastDecreaseAtShare) * (k_FastDecreaseAt - k_DecreaseAt) / (k_FastDecreaseAtShare - k_DecreaseAtShare);
            return Math.Min(over, 1f);
        }
    }
}
