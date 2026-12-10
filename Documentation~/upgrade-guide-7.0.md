---
uid: meta-openxr-upgrade-guide-7-0
---
# Upgrade to OpenXR Meta 7.0

Upgrade your project to Unity OpenXR: Meta 7.0.

Unity OpenXR: Meta 7.0 contains breaking changes that require action to successfully upgrade your project when you [upgrade the package](xref:um-upm-ui-update) from previous versions.

The following sections outline the changes you need to make to your project to use Unity OpenXR: Meta 7.0.

## AR Foundation 7.0 breaking changes

Unity OpenXR: Meta 7.0 requires AR Foundation 7.0, which contains breaking changes. For example, AR Foundation 7.0 renames `BoundedPlane` to [`XRPlane`](xref:UnityEngine.XR.ARSubsystems.XRPlane), and the Unity OpenXR: Meta plane subsystem ([`MetaOpenXRPlaneSubsystem`](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRPlaneSubsystem)) now uses `XRPlane`.

To upgrade your project, refer to [Upgrade to AR Foundation 7.0](xref:arfoundation-upgrade-guide-7-0).

## XR Composition Layers 7.0 breaking changes

Unity OpenXR: Meta 7.0 requires XR Composition Layers 7.0, which contains breaking changes.

To upgrade your project, refer to [Upgrade to Composition Layers 7.0](xref:xr-layers-upgrade-guide-7.0).

## Removed session availability checks

In AR Foundation 7.0, the APIs that check session availability separately from starting a session are obsolete and cause compiler errors. As a result, [`MetaOpenXRSessionSubsystem`](xref:UnityEngine.XR.OpenXR.Features.Meta.MetaOpenXRSessionSubsystem) no longer implements a session availability check.

The following table lists the obsolete AR Foundation APIs that `MetaOpenXRSessionSubsystem` no longer supports, and what to use instead.

| API | Remediation |
| :-- | :---------- |
| `XRSessionSubsystem.GetAvailabilityAsync` | Call [`XRResultStatus.IsSuccess`](xref:UnityEngine.XR.ARSubsystems.XRResultStatus.IsSuccess) on the result of [`TryStartAsync`](xref:UnityEngine.XR.ARSubsystems.XRSubsystem`3.TryStartAsync*) instead. |
| `ARSessionManager.CheckAvailability` | Call [`XRResultStatus.IsSuccess`](xref:UnityEngine.XR.ARSubsystems.XRResultStatus.IsSuccess) on the result of [`TryStartAsync`](xref:UnityEngine.XR.ARSubsystems.XRSubsystem`3.TryStartAsync*) instead. |

## Passthrough pre-splash screen setting

The Passthrough pre-splash screen now depends only on the **Passthrough Pre Splash Screen** setting of the **Meta Quest: Camera (Passthrough)** feature. Earlier versions also enabled it when the XR Composition Layers splash screen used a Passthrough background. If your app relied on that, enable the **Meta Quest: Camera (Passthrough)** feature and turn on its **Passthrough Pre Splash Screen** setting. For more information, refer to [Enable Passthrough pre-splash screen](xref:meta-openxr-camera-passthrough#pre-splash-screen).

## Additional resources

- [What's new in version 7.0](xref:meta-openxr-whats-new)
- [Changelog](xref:meta-openxr-changelog)
- [Switch to another version of a UPM package](xref:um-upm-ui-update) (Unity Manual)
