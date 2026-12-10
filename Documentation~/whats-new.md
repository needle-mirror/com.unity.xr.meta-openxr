---
uid: meta-openxr-whats-new
---
# What's new in version 7.0

Learn about the latest features, improvements, and deprecations in the latest update to Unity OpenXR: Meta.

Unity OpenXR: Meta 7.0 aligns the package version with Unity 7, adds support for AR Foundation plane geometry, raises the package's minimum requirements, updates the package for AR Foundation 7.0 and Unity 7000.0, and removes support for session availability APIs that are obsolete in AR Foundation 7.0.

For a full list of changes in this version including backward-compatible bug fixes, refer to the package [changelog](xref:meta-openxr-changelog).

## Plane geometry support

The Unity OpenXR: Meta plane subsystem supports [`XRPlaneSubsystem.GetPlaneGeometry`](xref:UnityEngine.XR.ARSubsystems.XRPlaneSubsystem.GetPlaneGeometry(UnityEngine.XR.ARSubsystems.TrackableId)). When you set the [plane provider type](xref:meta-openxr-planes#plane-provider-type) to `Xr Meta Spatial Entity Room Mesh`, planes supply a triangle mesh instead of boundary vertices. Refer to [Plane geometry](xref:meta-openxr-planes#plane-geometry) for more information.

## Package version alignment

The package version changed from 2.7 to 7.0 to align the package major version with Unity 7.

## Updated minimum requirements

- The minimum supported Unity Editor version is now 7000.0.
- The package requires OpenXR Plug-in 7.0.0-pre.1 or newer, AR Foundation 7.0.0-pre.1 or newer, and XR Composition Layers 7.0.0-pre.2 or newer.

For the full list of requirements, refer to [Install Unity OpenXR: Meta](xref:meta-openxr-install).

## Breaking changes

Unity OpenXR: Meta 7.0 contains breaking changes:

- The package requires AR Foundation 7.0, which contains breaking changes, such as the rename of `BoundedPlane` to [`XRPlane`](xref:UnityEngine.XR.ARSubsystems.XRPlane).
- The package requires XR Composition Layers 7.0, which contains breaking changes.
- `MetaOpenXRSessionSubsystem` no longer implements a session availability check, because the AR Foundation APIs that check session availability are obsolete and cause compiler errors.
- The Passthrough pre-splash screen no longer turns on when the XR Composition Layers splash screen uses a Passthrough background. It now depends only on the **Passthrough Pre Splash Screen** setting of the **Meta Quest: Camera (Passthrough)** feature.

To upgrade your project, refer to [Upgrade to OpenXR Meta 7.0](xref:meta-openxr-upgrade-guide-7-0).
