using System.Linq;
using Immersal;
using Immersal.XR;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

// Only the Android player copy starts with AR disabled. The source scene keeps
// its normal Editor setup and references, including the language button events.
public sealed class TabletPowerBuildProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.Android ||
            scene.path != "Assets/Immersal_Scene/Table_Immersal_SceneWork.unity")
            return;

        GameObject[] roots = scene.GetRootGameObjects();
        var manager = Find<DualInactivityManager>(roots);
        if (manager == null || !manager.enabled || !manager.Power.enableStandby)
            return;

        var languages = manager.GetComponent<NorwayMapLanguageManager>();
        var panel = languages?.LanguagePanel?.GetComponent<Image>();
        var canvas = panel?.GetComponentInParent<Canvas>(true);
        var origin = Find<XROrigin>(roots);
        var camera = origin?.GetComponentInChildren<ARCameraManager>(true);
        var session = Find<ARSession>(roots);
        var sdk = Find<ImmersalSDK>(roots);
        var space = Find<XRSpace>(roots);
        if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceOverlay ||
            camera == null || session == null || sdk == null || space == null)
        {
            Debug.LogWarning("Tablet standby skipped: expected the map's overlay, XR and Immersal objects.");
            return;
        }

        manager.Power.PrepareScene(session, camera, origin.gameObject, sdk, space, panel);
    }

    private static T Find<T>(GameObject[] roots) where T : Component
    {
        return roots.Select(root => root.GetComponentInChildren<T>(true)).FirstOrDefault(item => item != null);
    }
}
