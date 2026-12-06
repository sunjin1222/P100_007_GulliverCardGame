#if UNITY_EDITOR
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugSceneBuildProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null) return;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (DebugHandButton button in root.GetComponentsInChildren<DebugHandButton>(true))
                UnityEngine.Object.DestroyImmediate(button.gameObject);
        }
    }
}
#endif
