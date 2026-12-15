using UnityEditor;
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
