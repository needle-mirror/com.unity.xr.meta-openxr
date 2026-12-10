using UnityEngine;
using UnityEngine.Rendering;
using Unity.XR.CoreUtils.Editor;
#if URP_7_OR_NEWER
using UnityEngine.Rendering.Universal;
#endif // URP_7_OR_NEWER

namespace UnityEditor.XR.OpenXR.Features.Meta
{
    static class SoftShadowsMetaOpenXRValidationRules
    {
        const string k_Category = "Meta Quest Support";
        const string k_ValidationMessage = "[Optional] Soft shadows can negatively impact performance on Meta Quest, disabling soft shadows is recommended";
        const string k_FixItMessage = "Open the Universal Render Pipeline Asset in the Editor for modification.";

        [InitializeOnLoadMethod]
        static void AddSoftShadowsMetaOpenXRValidationRules()
        {
            var softShadowsMetaOpenXRRules = new[]
            {
                new BuildValidationRule
                {
                    Category = k_Category,
                    Message = k_ValidationMessage,
                    IsRuleEnabled = () =>
                    {
                        return XRManagerEditorUtility.IsMetaOpenXRTheActiveBuildTarget() && SoftShadowsEnabled();
                    },
                    CheckPredicate = () => { return false; },
                    FixItMessage = k_FixItMessage,
                    FixIt = SoftShadowFixItButtonPress,
                    Error = false
                }
            };
            BuildValidator.AddRules(BuildTargetGroup.Android, softShadowsMetaOpenXRRules);
        }

        private static bool SoftShadowsEnabled()
        {
            RenderPipelineAsset currentRenderPipelineAsset = GraphicsSettings.currentRenderPipeline;

#if URP_7_OR_NEWER
            UniversalRenderPipelineAsset urpAsset = currentRenderPipelineAsset as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
                return urpAsset.supportsSoftShadows;
            }
#endif // URP_7_OR_NEWER

            return false;
        }

        private static void SoftShadowFixItButtonPress()
        {
            RenderPipelineAsset currentRenderPipelineAsset = GraphicsSettings.currentRenderPipeline;

#if URP_7_OR_NEWER
            UniversalRenderPipelineAsset urpAsset = currentRenderPipelineAsset as UniversalRenderPipelineAsset;
            if (urpAsset != null)
            {
#if UNITY_6000_3_OR_NEWER
                var urpAssetID = urpAsset.GetEntityId();
#else
                var urpAssetID = urpAsset.GetInstanceID();
#endif
                if (AssetDatabase.CanOpenAssetInEditor(urpAssetID))
                    AssetDatabase.OpenAsset(urpAssetID);
                else
                    Debug.LogWarning("Unable to open URP asset in Editor.");
                return;
            }
#endif // URP_7_OR_NEWER

            Debug.LogWarning("Unable to disable soft shadows.");
        }
    }
}
