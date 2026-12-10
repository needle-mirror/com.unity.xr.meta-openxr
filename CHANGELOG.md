---
uid: meta-openxr-changelog
---
# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [7.0.0-pre.2] - 2026-12-10

### Added

- Added an override of `XRPlaneSubsystem.Provider.GetPlaneGeometry` to the Meta OpenXR plane subsystem.
- Added support for [XRPlaneSubsystemDescriptor.supportedGeometry](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystemDescriptor.supportedGeometry). When the [plane provider type](xref:meta-openxr-planes#plane-provider-type) is set to `Xr Meta Spatial Entity Room Mesh`, planes supply a triangle mesh instead of boundary vertices. Refer to [Plane geometry](xref:meta-openxr-planes#plane-geometry) for more information.
- Added a Meta OpenXR provider for Adaptive Performance, available when the Adaptive Performance Android package is installed. It extends the Android provider with CPU and GPU utilization from the frame times that the Meta Quest OpenXR runtime reports. When the runtime doesn't report the app's CPU time, CPU utilization uses the CPU frame time from Frame Timing Stats. To use the provider, select **Meta OpenXR Provider** for Android in the **Adaptive Performance** settings or in the Meta Quest build profile. Its settings are under **Adaptive Performance** > **Meta OpenXR**.
- Added **Meta Quest Support** project validation rules for the Meta OpenXR provider for Adaptive Performance. An optional rule installs the Adaptive Performance Android package that the provider needs, for Meta Quest projects with Adaptive Performance enabled. Another rule enables **Frame Timing Stats** when the provider is selected, which its CPU utilization and the Android provider's performance hints use.

### Changed

- Changed the `AlphaBlendExtension.OnDestroy` override to `protected` to match its base method in XR Composition Layers 7.0.0-pre.2.
- Changed the minimum dependency version of XR Composition Layers from 7.0.0-pre.1 to 7.0.0-pre.2.
- Changed the soft shadows project validation rule to check only the Universal Render Pipeline asset. Unity 7000.0 doesn't support the Built-in Render Pipeline, and the rule no longer reads or sets `QualitySettings.shadows`, which is obsolete as of Unity 7000.0.0a22.
- Changed the Passthrough pre-splash screen to depend only on the **Passthrough Pre Splash Screen** setting of the **Meta Quest: Camera (Passthrough)** feature. Earlier versions also added it to the Android manifest when the XR Composition Layers splash screen used a Passthrough background. To keep the Passthrough pre-splash screen, enable the **Meta Quest: Camera (Passthrough)** feature and turn on its **Passthrough Pre Splash Screen** setting. For more information, refer to [Enable Passthrough pre-splash screen](xref:meta-openxr-camera-passthrough#pre-splash-screen).

### Fixed

- Fixed a crash on the CoreCLR scripting backend when entering Play mode a second time in a project that uses Meta Quest features such as Boundary Visibility. The callback delegates passed to the native plug-in are now kept alive, so the garbage collector can no longer free them while native code still holds their function pointers.

## [7.0.0-pre.1] - 2026-11-14

### Changed

- Changed Meta-OpenXR package version to 7.0.0-pre.1.
- Changed the minimum Unity version from 6000.0 to 7000.0.
- Changed the minimum dependency version of AR Foundation from 6.6.0 to 7.0.0-pre.1.
- Changed the minimum dependency version of XR Composition Layers from 2.4.0 to 7.0.0-pre.1.
- Changed `PassthroughLayerData` to no longer assign the default value of `CompositionLayerDataAttribute.SuggestedExtenstionTypes`, and marked the `AlphaBlendExtension.OnDestroy` override obsolete to match its base method. Both are obsolete in XR Composition Layers 7.0.0-pre.1.
- Updated the plane subsystem to use [XRPlane](xref:UnityEngine.XR.ARSubsystems.XRPlane), which replaces `BoundedPlane` in AR Foundation 7.0.

### Removed

- Removed the session subsystem's implementation of session availability checks, because `XRSessionSubsystem.GetAvailabilityAsync` is obsolete as of AR Foundation 7.0. To check whether a session is supported on the device, call [XRResultStatus.IsSuccess](xref:UnityEngine.XR.ARSubsystems.XRResultStatus.IsSuccess) on the result of [TryStartAsync](xref:UnityEngine.XR.ARSubsystems.XRSubsystem`3.TryStartAsync*) instead. For more information, refer to [Upgrade to OpenXR Meta 7.0](xref:meta-openxr-upgrade-guide-7-0).

### Fixed

- Fixed a rare issue where plug-in lifecycle could possibly become out of sync with your enabled OpenXR settings.

## [2.7.0] - 2026-10-16

### Fixed

- Fixed an issue where room layout discovery called `xrDiscoverSpacesMETA` on runtimes that don't support `XR_META_spatial_entity_discovery`, such as Android XR, which logged errors every frame while the app space was changing. Room layout discovery now only runs while the plane or bounding box subsystem exists.
- Fixed issues related to the `AutoStaticsCleanupAttribute`, as required by Unity versions 6000.7.0b1 and newer.
- Fixed compiler warnings from usages of APIs that are deprecated as of AR Foundation 6.7.
- Fixed an issue where `ColocationDiscoveryFeature.advertisementState` and `ColocationDiscoveryFeature.discoveryState` weren't reset when the OpenXR instance was destroyed, which caused later calls to start colocation advertisement or discovery to fail with a validation error after XR was restarted, or after re-entering Play mode with domain reload disabled.
- Fixed an issue where the passthrough composition layer didn't destroy its native passthrough handles when the OpenXR session ended, and could later try to destroy handles from a previous session after XR was restarted or after re-entering Play mode with domain reload disabled.

## [2.6.1] - 2026-08-20

### Added

- Added `MetaSocialEyeGazeFeature` feature and `MetaSocialEyeGazeDevice` input device, providing left and right eye gaze pose, tracking state, and confidence through Unity's Input System via the `XR_FB_eye_tracking_social` OpenXR extension. Refer to [Social eye gaze](xref:meta-openxr-social-eye-gaze) for more information.

### Changed

- Improved performance by around 30% when converting acquired CPU camera images from YUV to `RGBA32` on Meta Quest.
- Changed the minimum OpenXR Plug-in dependency version from 1.15.1 to 1.18.0.
- Changed the minimum AR Foundation dependency version from 6.5.0 to 6.6.0.
- Changed the minimum XR Core Utils dependency version from 2.5.1 to 2.6.0.
- Changed the `Unity.XR.MetaOpenXR` runtime assembly to be included for `WindowsStandalone64` and `macOSStandalone` in addition to previously included platforms. This change allows you to build standalone Windows and macOS apps with this package, and fixes issue [UUM-140740](https://issuetracker.unity.com/issues/21880/error-a-scripted-object-has-a-different-serialization-layout-when-loading-is-thrown-when-building-a-project-with-development-build).

### Fixed

- Fixed the camera subsystem so that Passthrough pixels are no longer tinted by non-black Camera background colors when the color alpha value is zero. ([MOXRB-179](https://issuetracker.unity3d.com/issues/passthrough-shows-background-color-tint-when-camera-clear-color-alpha-is-set-to-0))
- Fixed the Meta Quest Camera feature so that automatically fixing your camera's clear flags can no longer possibly throw a `NullReferenceException`.
- Fixed internal Android App Manifest logic so that required Android Manifest entries are processed regardless of whether the Meta Quest Session feature is enabled for the Android build target.
- Fixed usages of APIs that were deprecated in AR Foundation 6.6.0-pre.1.

## [2.6.0-pre.1] - 2026-04-12

### Added

- Added support for CPU camera image individual left/right eye and synchronized stereo pair via [MetaOpenXRCameraSubsystem.TryAcquireLatestCpuImageForPosition](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.TryAcquireLatestCpuImageForPosition(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.CameraPosition,UnityEngine.XR.ARSubsystems.XRCpuImage.Cinfo@)), [MetaOpenXRCameraSubsystem.TryAcquireLatestStereoCpuImagePair](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.TryAcquireLatestStereoCpuImagePair(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.XRCpuImagePair@)), and [MetaOpenXRCameraSubsystem.SetMaxStereoSyncAttempts](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.SetMaxStereoSyncAttempts(System.Int32)) for tuning stereo timestamp matching. Refer to [Access images via CPU](xref:meta-openxr-camera-image-capture#access-images-via-cpu) for more information.

- Added support for GPU camera image left/right single acquire and synchronized stereo pair via [MetaOpenXRCameraSubsystem.TryAcquireLatestGpuImageForPosition](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.TryAcquireLatestGpuImageForPosition(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.CameraPosition,UnityEngine.XR.ARSubsystems.XRTextureDescriptor@)), [MetaOpenXRCameraSubsystem.ReleaseGpuImageForPosition](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.ReleaseGpuImageForPosition(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.CameraPosition,UnityEngine.XR.ARSubsystems.XRTextureDescriptor)), [MetaOpenXRCameraSubsystem.TryAcquireLatestStereoGpuImagePair](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.TryAcquireLatestStereoGpuImagePair(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.XRTextureDescriptorPair@)), and [MetaOpenXRCameraSubsystem.ReleaseStereoGpuImagePair](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.ReleaseStereoGpuImagePair(UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.XRTextureDescriptorPair)). Refer to [Access images via GPU](xref:meta-openxr-camera-image-capture#access-images-via-gpu) for more information.

### Fixed

- Fixed a rare issue where the Editor could unexpectedly quit after entering and exiting Play mode with Meta Horizon Link, if `UnityOpenXRMeta_XrFuncTable_ClearCachedFunc` was called after the OpenXR loader was deinitialized.

## [2.5.0] - 2026-03-27

### Changed

- Changed [MetaOpenXROcclusionSubsystem](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXROcclusionSubsystem) to use the runtime-provided depth timestamp if supported. The previous implementation gave the frame's predicted display time as the depth timestamp.
- Changed the minimum dependency version of XR Composition Layers from 2.3.0 to 2.4.0 to ensure that you have access to latest bug fixes.
- Changed the minimum dependency version of AR Foundation from 6.5.0-pre.1 to 6.5.0.

### Fixed

- Fixed `BoundaryVisibilityFeature` so that it no longer causes Meta Horizon Link to unexpectedly quit if you enter Play mode, exit Play mode, then re-enter Play mode while the Boundary Visibility feature is enabled. ([UUM-135935](https://issuetracker.unity3d.com/issues/crash-on-unityopenxrmeta-xrfunctable-clearcachedfunc-when-starting-stopping-and-then-starting-meta-quest-link-using-openxr-meta-in-play-mode-every-second-time))

## [2.5.0-pre.1] - 2026-02-03

### Added

- Added a setting to the AR Camera Feature that allows you to enable passthrough before the splash screen is displayed. Refer to [Passthrough pre-splash screen](xref:meta-openxr-camera-passthrough#pre-splash-screen) for details.

### Changed

- Changed the minimum XR Composition Layers dependency version from 2.2.0 to 2.3.0.
-  Camera image-related user permissions are now only added to the Android manifest if the user opts in to use camera image functionality. Refer to [Image capture](xref:meta-openxr-camera-image-capture) for more information.
- macOS binaries are now code signed.
- Changed AR Foundation dependency version from 6.4.0 to 6.5.0-pre.1.

### Fixed

- Fixed usages of APIs in `MetaOpenXRAnchorSubsystem` that were deprecated in AR Foundation 6.4.0.
- Fixed usages of APIs in `MetaOpenXRPlaneSubsystem` that were deprecated in AR Foundation 6.5.0.
- Fixed the Meta Quest Planes feature so that the plane classification `InnerWallFace` is recognized correctly when using the room mesh provider type.
- Fixed the session, camera, and raycast subsystems so that they are not stripped if you set your project's [managed code stripping](https://docs.unity3d.com/6000.3/Documentation/Manual/managed-code-stripping-configure.html) level to **High**.
- Fixed an issue that could cause `MetaOpenXRRaycastSubsystem` to incorrectly ignore a ray cast distance limit.
- Fixed an issue where plane geometry was sometimes incorrect when setting the [plane provider type](xref:meta-openxr-planes#plane-provider-type) to Xr Meta Spatial Entity Room Mesh.

## [2.4.0] - 2025-12-05

### Added

- Added support for GPU camera image capture via [MetaOpenXRCameraSubsystem.TryAcquireLatestGpuImage](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.TryAcquireLatestGpuImage(UnityEngine.XR.ARSubsystems.XRTextureDescriptor@)) and [MetaOpenXRCameraSubsystem.ReleaseGpuImage](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRCameraSubsystem.ReleaseGpuImage(UnityEngine.XR.ARSubsystems.XRTextureDescriptor)). Refer to [Access images via GPU](xref:meta-openxr-camera-image-capture#access-images-via-gpu) for more information.
- Added provider-specific [Raycast methods](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRRaycastSubsystem.RaycastEnvironment(UnityEngine.Ray)) for getting information about the [EnvironmentRaycastHitStatus](xref:UnityEngine.XR.OpenXR.Features.Meta.EnvironmentRaycastHitStatus) along with the XRRaycastHit.
- Added a selectable [plane provider type](xref:meta-openxr-planes#plane-provider-type) property to the Meta Quest Planes feature, which enables you to opt in to the new High Fidelity Scene capability in Horizon OS.

### Changed

- Changed the minimum dependency version of the XR Composition Layers package from 2.1.1 to 2.2.0, which fixes a compile error in Unity 6.4 due to the removal of URP compatibility mode in that Editor version.
- Changed AR Foundation dependency version from 6.4.0-pre.1 to 6.4.0.

### Fixed

- Fixed the `MetaOpenXRCameraSubsystem` so that it destroys and recreates the passthrough composition layer when the subsystem is stopped and started within the same frame.

## [2.4.0-pre.1] - 2025-10-10

### Added

- Added support for CPU camera image capture, and camera display-related render matrices.

### Changed

- Changed AR Foundation dependency version from 6.3.0 to 6.4.0-pre.1.

## [2.3.0] - 2025-10-03

### Changed

- Changed the minimum AR Foundation dependency version from 6.3.0-pre.2 to 6.3.0, upgrading to a verified release version.
- Changed the minimum XR Composition Layers dependency version from 2.1.0 to 2.1.1 to ensure that you receive necessary bug fixes.
- Changed the minimum OpenXR Plug-in dependency version from 1.16.0-pre.1 to 1.15.1. Test code that depends on OpenXR Plug-in 1.16 is now conditionally compiled with a version define so we can depend on the verified 1.15 release.

### Fixed

- Fixed `MetaOpenXRAnchorSubsystem` so that `TryEraseAnchorsAsync`, `TryLoadAnchorsAsync`, and `TrySaveAnchorAsync` now correctly return a completed Awaitable if you pass them an input array of 0 anchors.
- Fixed `MetaOpenXRAnchorSubsystem` so that `TryEraseAnchorsAsync`, `TryLoadAnchorsAsync`, and `TrySaveAnchorsAsync` now correctly complete their erase, load, or save operations, respectively, even if the OpenXR runtime fails to enable required components on one or more anchors.

## [2.3.0-pre.2] - 2025-09-25

### Changed

- Changed AR Foundation dependency version from 6.3.0-pre.1 to 6.3.0-pre.2.

### Fixed

- Fixed the `MetaOpenXRCameraSubsystem` so that it correctly destroys the `PassthroughLayerData` when it is stopped.
- Fixed `MetaOpenXRPlaneSubsystem` so that it doesn't cause the app to unexpectedly quit if the subsystem is destroyed while hiding planes that don't match your chosen plane detection mode.
- Fixed the MetaOpenXROcclusionSubsystem so that it destroys all native resources when stopped, reducing its resource consumption while not in use.

## [2.3.0-pre.1] - 2025-08-28

### Added

- Added support for Environment Raycasts when raycasting with TrackableType.Depth

### Changed

- Changed AR Foundation dependency version from 6.2.0 to 6.3.0-pre.1.
- Changed the minimum version of the XR Composition Layers dependency from 2.0.0 to 2.1.0, as 2.0.0 is no longer supported.

### Fixed

- Fixed a possible `NullReferenceException` when installing Unity OpenXR: Meta in a new project. ([MOXRB-151](https://issuetracker.unity3d.com/issues/installing-unity-openxr-meta-package-throws-nullreferenceexception-error))
- Fixed the `MetaOpenXRPassthroughLayer` so that passthrough correctly displays when the app is resumed after being suspended for a system permission dialogue.

## [2.2.0] - 2025-06-23

### Changed

- Changed the minimum version of the OpenXR Plug-in dependency from 1.14.0 to 1.15.0-pre.1.

### Fixed

- Fixed the Android manifest build logic so that `com.oculus.permission.USE_ANCHOR_API` is correctly applied if you enable Planes, Bounding Boxes, or Meshes, but not Anchors.
- Fixed the `MetaOpenXRCameraSubsystem` so that it correctly destroys the `PassthroughLayerData` when it is stopped.
- Fixed an issue where buonding boxes were not relocalizing while an app was resumed after being paused for scene capture or sleep.

## [2.2.0-pre.1] - 2025-05-06

### Added

- Added support for the new `BoundedPlane.parentId` and `XRBoundingBox.parentId` fields in AR Foundation 6.2. Support is implemented via the `XR_FB_spatial_entity_container` OpenXR extension.
- Added a setting to the Meta Quest Boundary Visibility feature that allows you to automatically suppress boundary visibility without writing any code. Refer to [Suppress boundary visibility automatically](xref:meta-openxr-boundary-visibility#suppress-automatically) for details.
- Added overrides for `XRAnchorSubsystem.TrySaveAnchorsAsync`, `XRAnchorSubsystem.TryLoadAnchorsAsync`, and `XRAnchorSubsystem.TryEraseAnchorsAsync` that improve performance when saving, loading, and erasing a batch of anchors on Meta Quest.
- Added `PlaneProviderType` and `ARPlaneFeature.planeProviderType`. These APIs lay the groundwork for future work.
- Added `XR_META_spatial_entity_sharing` and `XR_META_spatial_entity_group_sharing` OpenXR extensions to the **Meta Quest: Anchors** feature to support shared spatial anchors in a future update.
- Added a new property [MetaOpenXRAnchorSubsystem.sharedAnchorsGroupId](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRAnchorSubsystem.sharedAnchorsGroupId) for setting the group Id that is used when sharing anchors.
- Added android permission requirement `com.oculus.permission.IMPORT_EXPORT_IOT_MAP_DATA` to support shared anchors.
- Added support for sharing and loading shared anchors between colocated users. Refer to [Shared Anchors](xref:meta-openxr-shared-anchors) docs for more info.
- Added support for [Colocation Discovery](xref:meta-openxr-colocation-discovery) to discover physically colocated devices running the same app.
- Fixed the native plug-in so that it correctly deletes cached OpenXR function pointers after the OpenXR session ends.

### Changed

- Recompiled the native plug-in with support for [16 KB page sizes](https://developer.android.com/guide/practices/page-sizes) on Android 15 or newer.
- Re-implemented the Meta Quest Camera (Passthrough) feature using the XR Composition Layers package, allowing you more customization options for how Passthrough images are composited into your app. If you choose not to customize your app's composition layers, the `MetaOpenXRCameraSubsystem` will create the required components at runtime for you. Refer to [Composition layers](xref:meta-openxr-camera-composition-layers) for more information.
- Changed the `MetaOpenXRPlaneSubystem` so that it doesn't log any errors if `xrGetSpaceBoundingBox2DFB` fails. There is a known issue in Meta Quest software version v74 and newer that causes this API repeatedly fail in some cases.

### Fixed

- Fixed the `MetaOpenXRAnchorSubsystem` so that it correctly registers its `subsystemTypeOverride`, allowing you to typecast instances of `XRAnchorSubsystem` to `MetaOpenXRAnchorSubsystem`.
- Fixed meshing subsystem not working with Meta Quest Link.
- Fixed an issue where Space Discovery and Space Persistence were required to enable the Meta Quest Anchors feature.
- Fixed the `MetaOpenXRAnchorSubsystem` so that `TrySaveAnchorAsync`, `TryLoadAnchorsAsync`, and `TryEraseAnchorsAsync` no longer throws an exception when the scripting define `ENABLE_UNITY_COLLECTIONS_CHECKS` is present.
- Fixed `MetaOpenXRAnchorSubsystem` so that loading persistent anchors now correctly assigns their `nativePtr`.
- Fixed the following features: Meta Quest Bounding Boxes, Meta Quest Display Utilities, Meta Quest Meshing, and Meta Quest Planes, so that they disable themselves and do not attempt to create any relevant subsystems if the OpenXR runtime does not support the required capabilities.
- Fixed the `MetaOpenXROcclusionSubsystem` so that it no longer logs an error if you create and destroy the subsystem without ever starting it.

## [2.1.0] - 2025-02-19

### Added

- Added support for DirectX 12 and DirectX 11 to the Meta Quest Occlusion feature.

### Fixed

- Fixed the `MetaOpenXRAnchorSubsystem` so that it correctly cancels Awaitables when the subsystem is destroyed.
- Fixed `MetaOpenXRPlaneSubsystem`, `MetaOpenXRBoundingBoxSubsystem`, and `ARMeshFeature` so that when doffing and re-donning the headset, trackables are no longer reported as removed during the brief time while the headset is re-establishing tracking.

## [2.1.0-pre.1] - 2024-12-27

### Added

- Added a validation rule to warn you that soft shadows can negatively affect performance for Meta Quest.
- Added Scene setup documentation to clarify best practices for requesting Android system permissions.
- Added support for running scenes in the editor via [Quest Link](xref:meta-openxr-link).
- Added a public class [MetaOpenXRFeature](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRFeature) as the new base class for OpenXR features in this package.
- Added the Meta Quest Boundary Visibility feature, which enables you to suppress the visibility of the boundary so users can move freely with Passthrough enabled. Refer to [Boundary visibility](xref:meta-openxr-boundary-visibility) for more information.
- Added support for [Occlusion](xref:meta-openxr-occlusion).

### Changed

- Changed the **Meta Quest: Bounding boxes**, **Meta Quest: Anchors**, **Meta Quest: Meshing**, and **Meta Quest: Planes** features implementation to replace the use of `XR_FB_spatial_entity_query` and `XR_FB_spatial_entity_storage` with newer OpenXR extensions from Meta. This is a backwards-compatible change with no effect on your code.
- Changed the **Meta Quest: Camera (Passthrough)** feature to no longer enable the `XR_FB_composition_layer_alpha_blend` OpenXR extension. This is a backwards-compatible change with no effect on your code.
- Changed the severity level of validation rules for features that depend on **Meta Quest: Session** from Warning to Error. These features are unusable at runtime if **Meta Quest: Session** is not enabled, so Error is the appropriate severity level for the validation rules.
- Changed the dependency version of XR Core Utilities from 2.4.0 to 2.5.1.

### Removed

- Removed a validation rule that warned you if your currently open scene did not have an `ARCameraManager` component while the **Meta Quest: Camera (Passthrough)** feature was enabled. Too often this warning was a false positive for valid project setups, so it wasn't helpful.

### Fixed

- Fixed an issue with [BoundedPlane.nativePtr](xref:UnityEngine.XR.ARSubsystems.BoundedPlane.nativePtr), [XRBoundingBox.nativePtr](xref:UnityEngine.XR.ARSubsystems.XRBoundingBox.nativePtr), and [XRAnchor.nativePtr](xref:UnityEngine.XR.ARSubsystems.XRAnchor.nativePtr) so they now return a pointer to a struct with a version number and a pointer to the `XrSpace` handle of their respective trackable type. Refer to [Plane native pointer](xref:meta-openxr-planes#native-pointer), [Bounding box native pointer](xref:meta-openxr-bounding-boxes#native-pointer), and [Anchor native pointer](xref:meta-openxr-anchors-feature#native-pointer) for more information.
- Fixed Android Manifest setup for builds so that if your app uses Bounding Boxes or Meshing but not Planes, your app's Android Manifest will now correctly declare the `com.oculus.permission.USE_SCENE` permission.
- Fixed the **Meta Quest: Display Utilities** feature so that it works correctly even when **Meta Quest: Session** is disabled. ([MOXRB-70](https://issuetracker.unity3d.com/product/unity/issues/guid/MOXRB-70))
- Fixed the **Meta Quest: Anchors** and **Meta Quest: Passthrough** features so they gracefully fail to create their subsystems if the OpenXR runtime does not support the required system properties.

## [2.0.0] - 2024-04-30

### Added

- Added support for saving anchors, loading anchors, and erasing anchors introduced in AR Foundation 6.
- Added explicit dependencies for the XR Plug-in Management and XR Core Utils packages, which were previously implicit.

### Changed

- Changed the `MetaOpenXRPlaneSubsystem` to correctly apply the [PlaneClassifications.InvisibleWallFace](xref:UnityEngine.XR.ARSubsystems.PlaneClassifications.InvisibleWallFace) semantic label for invisible wall faces.
- Changed the plane and bounding box subsystems to no longer attempt to request the Android system permission `com.oculus.permission.USE_SCENE` on your app's behalf. To use these features with OpenXR Plug-in version 1.11.0 or newer, your app must request this permission. Refer to [Spatial Data Permission](https://developer.oculus.com/documentation/unity/unity-spatial-data-perm/) (Meta Quest Developer Center) to learn how to request this permission.
- Changed minimum version of AR Foundation dependency from 6.0.0-pre.7 to 6.0.1.
- Changed minimum Unity Editor version from 2023.3 to 6000.0 as required by AR Foundation 6.0.1.
- Changed minimum version of OpenXR Plug-in dependency from 1.9.1 to 1.10.0.

### Fixed

- Fixed an issue where trackable poses would fail to update when the OpenXR runtime returned valid but untracked data.
- Fixed an issue where planes that should be classified as `WallArt` were classified as `Other`.

## [2.0.0-pre.1] - 2024-03-15

### Added

- Added support for the [ARPlane.classifications](xref:UnityEngine.XR.ARFoundation.ARPlane.classifications) data type introduced in AR Foundation 6.0, including new classification values and support for planes with multiple classifications.
- Added an API for the tracking of 3D bounding boxes. Refer to [Bounding boxes](xref:meta-openxr-bounding-boxes) for more information.
- Added support for the [Asynchronous TryAddAnchor API](xref:arfoundation-whats-new#asynchronous-anchor-creation) introduced in AR Foundation 6.
- Added [XRResultStatusExtensions](xref:UnityEngine.XR.OpenXR.Features.Meta.XRResultStatusExtensions), extending the [XRResultStatus](xref:UnityEngine.XR.ARSubsystems.XRResultStatus) type to support conversion to [XrResult](xref:UnityEngine.XR.OpenXR.NativeTypes.XrResult).
- Added support for `NotAxisAligned` plane detection mode introduced in AR Foundation 6.0.
- Added support for the [Meshing](xref:meta-openxr-meshing) subsystem.

### Changed

- Changed the AR Foundation dependency version to 6.0.0-pre.7.
- Changed the minimum version of Unity to 2023.3, as required by AR Foundation 6.0.0-pre.7.
- Changed the behavior of `MetaOpenXRSessionSubsystem.sessionId` to now return a non-empty, unique Guid value per Meta OpenXR session. You can access the session id using `XRSessionSubsystem.sessionId`.
- Changed the way the Android Manifest is written to override the `IAndroidManifestRequirementProvider` interface so that direct XML manipulation is not necessary.
- Changed the names of the Meta Quest features in the Editor to remove the "AR" prefix.
- Changed documentation to indicate that Meshing is now a supported feature.

### Fixed

- Fixed an issue where the subsystem descriptor for `MetaOpenXRPlaneSubsystem` incorrectly stated that horizontal plane detection, vertical plane detection, and classification were unsupported. These features have all been supported since the 1.0 release, and the subsystem descriptor now returns the correct values.
- Fixed a very rare issue where plane detection could possibly fail to update planes due to an unhandled error.

## [1.0.1] - 2023-11-02

### Changed

- Updated documentation to reflect changes to the **Room Setup** process including it being renamed to **Space Setup** and relocated to **Settings** > **Physical Space**

### Fixed

- Fixed an issue where Meta's OpenXR runtime would log a warning every frame for each `ARPlane` in the scene regarding the use of an older version of their OpenXR API for semantic labels.
- Fixed documentation links for Meta-OpenXR features in `Project Settings` > `XR Plug-in Management` > `OpenXR`.

## [1.0.0] - 2023-09-30

### Added

- Added new extension methods for the `XRDisplaySubsystem` to support getting the supported display refresh rates and requesting a display refresh rate. Refer to [Meta Quest Display Utilities](xref:meta-openxr-display-utilities) for more information.
- Added documentation for recommended settings when using [Universal Render Pipeline](xref:meta-openxr-graphics-settings#universal-render-pipeline).

### Changed

- Renamed the AR features in the `Meta Quest` OpenXR feature group for brevity and consistency.
- Changed the `ARPlaneFeature` implementation to request the Android permission `com.oculus.permission.USE_SCENE` on Start on OpenXR runtime versions 1.0.31 and newer, as required by the OpenXR specification.
- Changed the `Unity.XR.MetaOpenXR` runtime assembly to only be included on Android and Editor platforms. This was always intended, but previously the assembly had been included on all platforms.

### Fixed

- Fixed an issue where the `ARAnchorFeature` enabled more OpenXR extensions than were necessary for the `XRAnchorSubsystem` to function correctly.

## [0.2.1] - 2023-09-14

### Added

- Added `com.oculus.permission.USE_SCENE` permission to the manifest which will show a permission dialog to get user consent if scene data such as planes is requested.
- Added support for `XRSessionSubsystem`'s `trackingState` and `notTrackingReason`.
- Added support for [Scene capture](xref:meta-openxr-session#scene-capture).
- Added validation rules. Go to **Project Settings** > **XR Plug-in Management** > **Validation Rules** to check if your project settings match the validation rules.

### Changed

- Split **AR Foundation: Meta** Feature into separate OpenXR Features, one for each AR Foundation subsystem. Go to **Project Settings** > **XR Plug-in Management** > **OpenXR** to enable or disable these features.
- Changed minimum Unity version to 2022.3
- Updated linked OpenXR version to 1.0.28 from 1.0.25.
- Changed the package name from **Meta OpenXR Feature** to **Unity OpenXR: Meta**.
- Changed blending factors for blending Unity content over passthrough from [source alpha, 1 - source alpha] to [1, 1 - source alpha] to support rendering additive materials.

### Fixed

- Fixed Session availability API to properly check that an OpenXR session instance exists.

## [0.1.2] - 2023-06-28

### Fixed

- Fixed math operations for comparing structs with single-precision values.
- Fixed an issue where it was possible to incorrectly remove or update planes before they were added in some uncommon situations. This resulted in an `InvalidOperationException` in AR Foundation that is now no longer thrown.

## [0.1.1] - 2023-06-12

### Added

- Added support for getting plane boundary vertices via [XRPlaneSubsystem.GetBoundary](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetBoundary(UnityEngine.XR.ARSubsystems.TrackableId,Unity.Collections.Allocator,Unity.Collections.NativeArray{UnityEngine.Vector2}@)).
- Added support for getting plane alignment via [ARPlane.alignment](xref:UnityEngine.XR.ARFoundation.ARPlane.alignment) as well as [planeAlignmentThreshold](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRPlaneSubsystem.planeAlignmentThreshold). Refer to [Plane alignment](xref:meta-openxr-planes#plane-alignment) for more information.
- Added support for [plane classification](xref:UnityEngine.XR.ARSubsystems.PlaneClassification).
- Added support for planes to be updated and removed.
- Added a custom Editor for [ARCameraManager](xref:UnityEngine.XR.ARFoundation.ARCameraManager) to clarify that its serialized properties have no effect on Meta Passthrough.
- Added a custom Editor for [ARCameraBackground](xref:UnityEngine.XR.ARFoundation.ARCameraBackground) to clarify that it has no effect on Meta Quest devices.
- Added support for [requestedDetectionMode](xref:UnityEngine.XR.ARFoundation.ARPlaneManager.requestedDetectionMode) to filter horizontal and vertical planes.

### Changed

- Changed the `trackableId` property of planes to be backed by OpenXR's `uuid` field, instead of a monotonically increasing counter.
- Changed the display name of the AR Foundation Meta Quest feature.
- Grouped the Meta Quest OpenXR features in an OpenXR feature group.
- Passthrough layer is now composited behind AR content rather than alpha blended in front of it. This fixes an issue where AR opaques always appeared semi-transparent.

### Fixed

- Fixed an issue where the `trackingState` property of planes could be incorrectly reported in some rare cases.
- Fixed an issue where the center of a plane in plane space was incorrectly reported as a value other than (0, 0).
- Fixed an issue where `ARPlane`s were not removed if the `Redo Walls` action or the `Clear Room Set Up` action was performed through the Meta Quest menu.

## [0.1.0] - 2023-04-04

- This is the first release of Meta OpenXR Plugin `com.unity.xr.meta-openxr`.
