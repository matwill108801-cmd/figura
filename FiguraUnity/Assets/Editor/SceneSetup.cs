using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Figura.EditorTools
{
    public static class SceneSetup
    {
        public static void Build()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            foreach (var go in scene.GetRootGameObjects())
                Object.DestroyImmediate(go);
            var root = new GameObject("Game");
            root.AddComponent<GameDirector>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("FIGURA_SCENE_SAVED");
        }

        public static void BuildWindows()
        {
            PlayerSettings.productName = "ФИГУРА";
            var path = "Builds/Windows/Figura.exe";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError("FIGURA_BUILD_FAIL " + report.summary.result);
                EditorApplication.Exit(1);
                return;
            }
            Debug.Log("FIGURA_BUILD_OK " + path);
        }

        public static void Play()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            EditorApplication.update += Enter;
        }

        static void Enter()
        {
            EditorApplication.update -= Enter;
            EditorApplication.EnterPlaymode();
        }
    }
}
