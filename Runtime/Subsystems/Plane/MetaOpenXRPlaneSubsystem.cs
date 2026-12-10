using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.XR.CoreUtils;
using UnityEngine.Scripting;
using UnityEngine.XR.ARSubsystems;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace UnityEngine.XR.OpenXR.Features.Meta
{
    /// <summary>
    /// The Meta-OpenXR implementation of <see cref="XRPlaneSubsystem"/>, built with the OpenXR Meta Mobile SDK.
    /// Planes are provided based on bounded2d components or room mesh components present in your
    /// [Scene Model](https://developer.oculus.com/documentation/native/android/openxr-scene-overview#scene-model).
    /// </summary>
    [Preserve]
    public sealed class MetaOpenXRPlaneSubsystem : XRPlaneSubsystem
    {
        internal const string k_SubsystemId = "MetaOpenXR-Plane";

        const string k_AndroidScenePermission = "com.oculus.permission.USE_SCENE";

        /// <summary>
        /// Plane alignment is determined by calculating the offset of the normal vector components
        /// from 0. For horizontal planes, the x and z vector components are each checked to be
        /// within the threshold and the y vector component is used for vertical planes.
        /// </summary>
        /// <value>The threshold value in meters.</value>
        public static float planeAlignmentThreshold
        {
            get => MetaOpenXRPlaneProvider.planeAlignmentThreshold;
            set => MetaOpenXRPlaneProvider.planeAlignmentThreshold = value;
        }

        class MetaOpenXRPlaneProvider : Provider
        {
            bool m_HasDiscoveredPlanes;

            public override PlaneDetectionMode requestedPlaneDetectionMode
            {
                get => NativeApi.GetPlaneDetectionMode();
                set => NativeApi.SetPlaneDetectionMode(value);
            }

            public override PlaneDetectionMode currentPlaneDetectionMode => requestedPlaneDetectionMode;

            protected override bool TryInitialize()
            {
                ARPlaneFeature arPlaneFeature = OpenXRSettings.Instance.GetFeature<ARPlaneFeature>();
                NativeApi.Create(arPlaneFeature.planeProviderType);
                return true;
            }

            /// <summary>
            /// Plane alignment is determined by calculating the offset of the normal vector components
            /// from 0. For horizontal planes, the x and z vector components are each checked to be
            /// within the threshold and the y vector component is used for vertical planes.
            /// </summary>
            /// <value>The threshold value in meters.</value>
            internal static float planeAlignmentThreshold
            {
                get => NativeApi.GetPlaneAlignmentThreshold();
                set => NativeApi.SetPlaneAlignmentThreshold(value);
            }

            public override void Start()
            {
#if UNITY_ANDROID
                if (!Permission.HasUserAuthorizedPermission(k_AndroidScenePermission))
                    Debug.LogWarning($"Plane detection requires system permission {k_AndroidScenePermission}, but permission was not granted.");
#endif

                NativeApi.Start();
            }

            public override void Stop() => NativeApi.Stop();

            public override void Destroy() => NativeApi.Destroy();

            public override unsafe XRPlaneGeometry GetPlaneGeometry(TrackableId trackableId)
            {
                NativeApi.GetPlaneGeometry(in trackableId, out var nativeGeometry);

                // Planes from the XR_FB_scene provider type supply a boundary polygon only
                if (nativeGeometry.boundaryVertices != null)
                {
                    var boundaryVertices = WrapNativeBuffer<Vector2>(
                        nativeGeometry.boundaryVertices, nativeGeometry.boundaryVertexCount);

                    FlipBoundaryWindingOrder(boundaryVertices);
                    return new XRPlaneGeometry(boundaryVertices, default, default);
                }

                // Planes from the room mesh provider type supply a triangle mesh only
                if (nativeGeometry.meshIndices == null)
                    return default;

                var meshVertices = WrapNativeBuffer<Vector2>(
                    nativeGeometry.meshVertices, nativeGeometry.meshVertexCount);
                var meshIndices = WrapNativeBuffer<int>(
                    nativeGeometry.meshIndices, nativeGeometry.meshIndexCount);

                return new XRPlaneGeometry(default, meshVertices, meshIndices);
            }

            static unsafe NativeArray<T> WrapNativeBuffer<T>(void* buffer, uint length) where T : struct
            {
                int lengthAsInt = (int)length;

                if (lengthAsInt < 0)
                {
                    throw new OverflowException("Exceeded the maximum number of plane geometry elements.");
                }

                var array = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>(
                    buffer, lengthAsInt, Allocator.None);

#if ENABLE_UNITY_COLLECTIONS_CHECKS
                NativeArrayUnsafeUtility.SetAtomicSafetyHandle(
                    ref array, AtomicSafetyHandle.GetTempUnsafePtrSliceHandle());
#endif

                return array;
            }

            /// <summary>
            /// Must match <c>UXRPlaneGeometry</c> in <c>PlaneTypes.h</c>.
            /// </summary>
            [StructLayout(LayoutKind.Sequential)]
            unsafe struct NativePlaneGeometry
            {
                public void* boundaryVertices;
                public uint boundaryVertexCount;
                public void* meshVertices;
                public uint meshVertexCount;
                public void* meshIndices;
                public uint meshIndexCount;
            }

            [Obsolete]
            public override unsafe void GetBoundary(
                TrackableId trackableId,
                Allocator allocator,
                ref NativeArray<Vector2> boundary)
            {
                uint vertexCount = NativeApi.GetBoundaryVertexCount(in trackableId);
                int vertexCountAsInt = (int)vertexCount;

                if (vertexCountAsInt < 0)
                {
                    throw new OverflowException("Exceeded the maximum number of boundary vertices.");
                }

                NativeArrayUtils.EnsureExactSize(ref boundary, vertexCountAsInt, allocator);
                NativeApi.GetBoundaryVertexData(in trackableId, boundary.GetUnsafePtr(), vertexCountAsInt);

                FlipBoundaryWindingOrder(boundary);
            }

            static void FlipBoundaryWindingOrder(NativeArray<Vector2> vertices)
            {
                var half = vertices.Length / 2;
                for (var i = 0; i < half; ++i)
                {
                    var j = vertices.Length - 1 - i;
                    (vertices[j], vertices[i]) = (vertices[i], vertices[j]);
                }
            }

            public override unsafe TrackableChanges<XRPlane> GetChanges(XRPlane defaultPlane, Allocator allocator)
            {
                NativeApi.GetChanges(
                    out var addedPtr, out var addedCount,
                    out var updatedPtr, out var updatedCount,
                    out var removedPtr, out var removedCount,
                    out var elementSize);

                try
                {
                    return new TrackableChanges<XRPlane>(
                        addedPtr, addedCount,
                        updatedPtr, updatedCount,
                        removedPtr, removedCount,
                        defaultPlane, elementSize,
                        allocator);
                }
                finally
                {
                    NativeApi.ReleaseChanges();
                }
            }

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
            static void RegisterDescriptor()
            {
                XRPlaneSubsystemDescriptor.Register(new XRPlaneSubsystemDescriptor.Cinfo
                {
                    id = k_SubsystemId,
                    providerType = typeof(MetaOpenXRPlaneProvider),
                    subsystemTypeOverride = typeof(MetaOpenXRPlaneSubsystem),
                    supportsHorizontalPlaneDetection = true,
                    supportsVerticalPlaneDetection = true,
                    supportsArbitraryPlaneDetection = true,
                    supportsBoundaryVerticesDelegate = () => true,
                    supportsClassificationDelegate = () => true,
                    supportedGeometryDelegate = GetSupportedGeometry
                });
            }

            static PlaneGeometryType GetSupportedGeometry()
            {
                var arPlaneFeature = OpenXRSettings.Instance?.GetFeature<ARPlaneFeature>();

                // Every plane from the room mesh provider type has a triangle mesh, either from the runtime or
                // triangulated from the boundary
                if (arPlaneFeature != null
                    && arPlaneFeature.planeProviderType == PlaneProviderType.XrMetaSpatialEntityRoomMesh)
                {
                    return PlaneGeometryType.TriangleMesh;
                }

                return PlaneGeometryType.BoundaryVertices;
            }

            static class NativeApi
            {
                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_Create")]
                public static extern void Create(PlaneProviderType planeProviderType);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_Start")]
                public static extern void Start();

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_Stop")]
                public static extern void Stop();

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_Destroy")]
                public static extern void Destroy();

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetChanges")]
                public static extern unsafe void GetChanges(
                    out void* addedPtr, out int addedCount,
                    out void* updatedPtr, out int updatedCount,
                    out void* removedPtr, out int removedCount,
                    out int elementSize);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_SetPlaneAlignmentThreshold")]
                public static extern void SetPlaneAlignmentThreshold(float epsilon);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetPlaneAlignmentThreshold")]
                public static extern float GetPlaneAlignmentThreshold();

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_SetPlaneDetectionMode")]
                public static extern void SetPlaneDetectionMode(PlaneDetectionMode planeDetectionMode);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetPlaneDetectionMode")]
                public static extern PlaneDetectionMode GetPlaneDetectionMode();

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetBoundaryVertexCount")]
                public static extern uint GetBoundaryVertexCount(in TrackableId trackableId);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetBoundaryVertexData")]
                public static extern unsafe void GetBoundaryVertexData(in TrackableId trackableId, void* boundary, int numVertices);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_GetPlaneGeometry")]
                public static extern void GetPlaneGeometry(
                    in TrackableId trackableId, out NativePlaneGeometry geometry);

                [DllImport(Constants.k_ARFoundationLibrary, EntryPoint = "UnityOpenXRMeta_Plane_ReleaseChanges")]
                public static extern void ReleaseChanges();
            }
        }
    }
}
