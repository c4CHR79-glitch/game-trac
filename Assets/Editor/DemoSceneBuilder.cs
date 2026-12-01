using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameTrac.Editor
{
    public static class DemoSceneBuilder
    {
        [MenuItem("Game Trac/Create or reset demo city scene")]
        public static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject bootstrap = new GameObject("GameTrac Bootstrap");
            bootstrap.AddComponent<OpenWorldBootstrap>();
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("Demo scene saved to Assets/Scenes/Main.unity. Press Play to generate the city and test drive.");
        }
    }
}
