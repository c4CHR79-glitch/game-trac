using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameTrac.Editor
{
    public static class WindowsBuild
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Game Trac/Build Windows EXE")]
        public static void BuildWindowsExe()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!System.IO.File.Exists(ScenePath)) DemoSceneBuilder.CreateScene();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            string output = "Builds/Windows/GameTrac.exe";
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log($"Build Windows terminé : {System.IO.Path.GetFullPath(output)} ({report.summary.totalSize / (1024 * 1024)} MB)");
            else
                Debug.LogError($"Build Windows échoué : {report.summary.result}. Consulte la Console Unity.");
        }
    }
}
