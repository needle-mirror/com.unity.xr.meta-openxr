using System;
using System.Collections.Generic;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features.Meta;
using Unity.XR.CompositionLayers;
using Unity.XR.Management.AndroidManifest.Editor;

namespace UnityEditor.XR.OpenXR.Features.Meta
{
    // ReSharper disable once UnusedMember.Global
    class ModifyAndroidManifestMeta : IAndroidManifestRequirementProvider
    {
        public int callbackOrder => 2;

        public ManifestRequirement ProvideManifestRequirement()
        {
            var androidOpenXRSettings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            var elementsToAdd = new List<ManifestElement>();

            var arCameraFeature = androidOpenXRSettings.GetFeature<ARCameraFeature>();
            if (arCameraFeature != null && arCameraFeature.enabled)
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-feature" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.feature.PASSTHROUGH" },
                            { "required", "true" },
                        }
                    }
                );

                if (arCameraFeature.cameraImageSupportEnabled)
                {
                    elementsToAdd.Add(
                        new ManifestElement
                        {
                            ElementPath = new List<string> { "manifest", "uses-feature" },
                            Attributes = new Dictionary<string, string>
                            {
                                { "name", "android.hardware.camera" },
                                { "required", "false" },
                            }
                        }
                    );

                    elementsToAdd.Add(
                        new ManifestElement
                        {
                            ElementPath = new List<string> { "manifest", "uses-permission" },
                            Attributes = new Dictionary<string, string>
                            {
                                { "name", "com.oculus.permission.USE_PASSTHROUGH_CAMERA" },
                            }
                        }
                    );
                    elementsToAdd.Add(
                        new ManifestElement
                        {
                            ElementPath = new List<string> { "manifest", "uses-permission" },
                            Attributes = new Dictionary<string, string>
                            {
                                { "name", "horizonos.permission.HEADSET_CAMERA" },
                            }
                        }
                    );
                    elementsToAdd.Add(
                        new ManifestElement
                        {
                            ElementPath = new List<string> { "manifest", "uses-permission" },
                            Attributes = new Dictionary<string, string>
                            {
                                { "name", "android.permission.CAMERA" },
                            }
                        }
                    );
                }
            }

#pragma warning disable CS0618
            if ((arCameraFeature != null && arCameraFeature.enabled && arCameraFeature.passthroughPreSplashScreen)
                || CompositionLayersRuntimeSettings.PassthroughSplashScreenEnabled)
#pragma warning restore CS0618
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "application", "meta-data" },
                        Attributes = new Dictionary<string, string>
                        {
                                { "name", "com.oculus.ossplash.background" },
                                { "value", "passthrough-contextual" },
                        }
                    }
                );
            }

            var arAnchorFeature = androidOpenXRSettings.GetFeature<ARAnchorFeature>();
            if (arAnchorFeature != null && arAnchorFeature.enabled)
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.IMPORT_EXPORT_IOT_MAP_DATA" },
                        }
                    }
                );
            }

            var arPlaneFeature = androidOpenXRSettings.GetFeature<ARPlaneFeature>();
            var arBoundingBoxFeature = androidOpenXRSettings.GetFeature<ARBoundingBoxFeature>();
            var arMeshFeature = androidOpenXRSettings.GetFeature<ARMeshFeature>();
            var arRaycastFeature = androidOpenXRSettings.GetFeature<ARRaycastFeature>();
            if ((arPlaneFeature != null && arPlaneFeature.enabled)
                || (arBoundingBoxFeature != null && arBoundingBoxFeature.enabled)
                || (arMeshFeature != null && arMeshFeature.enabled)
                || (arRaycastFeature != null && arRaycastFeature.enabled))
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.USE_SCENE" },
                        }
                    }
                );
            }

            // USE_ANCHOR_API is required for any feature that uses XR_FB_spatial_entity
            if ((arAnchorFeature != null && arAnchorFeature.enabled)
                || (arPlaneFeature != null && arPlaneFeature.enabled)
                || (arBoundingBoxFeature != null && arBoundingBoxFeature.enabled)
                || (arMeshFeature != null && arMeshFeature.enabled)
                || (arRaycastFeature != null && arRaycastFeature.enabled))
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.USE_ANCHOR_API" },
                        }
                    }
                );
            }

            var boundaryVisibilityFeature = androidOpenXRSettings.GetFeature<BoundaryVisibilityFeature>();
            if (boundaryVisibilityFeature != null && boundaryVisibilityFeature.enabled)
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.BOUNDARY_VISIBILITY" },
                        }
                    }
                );
            }

            var colocationDiscoveryFeature = androidOpenXRSettings.GetFeature<ColocationDiscoveryFeature>();
            if (colocationDiscoveryFeature != null && colocationDiscoveryFeature.enabled)
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.USE_COLOCATION_DISCOVERY_API" },
                        }
                    }
                );
            }

            var socialEyeGaze = androidOpenXRSettings.GetFeature<MetaSocialEyeGazeFeature>();
            if (socialEyeGaze != null && socialEyeGaze.enabled)
            {
                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-feature" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "oculus.software.eye_tracking" },
                            { "required", socialEyeGaze.eyeTrackingRequired ? "true" : "false" },
                        }
                    }
                );

                elementsToAdd.Add(
                    new ManifestElement
                    {
                        ElementPath = new List<string> { "manifest", "uses-permission" },
                        Attributes = new Dictionary<string, string>
                        {
                            { "name", "com.oculus.permission.EYE_TRACKING" },
                        }
                    }
                );
            }

            return new ManifestRequirement
            {
                SupportedXRLoaders = new HashSet<Type>
                {
                    typeof(OpenXRLoader)
                },
                OverrideElements = elementsToAdd
            };
        }
    }
}
