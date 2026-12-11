using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public static class Setup {
    static Setup() {
        EditorApplication.delayCall += () => {
            const string path = "Assets/Main.unity";
            if (EditorApplication.isPlayingOrWillChangePlaymode || System.IO.File.Exists(path)) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            EditorSceneManager.SaveScene(scene, path);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        };
    }
}
