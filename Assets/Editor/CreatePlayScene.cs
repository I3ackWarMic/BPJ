#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IteraQuest.EditorTools
{
    public static class CreatePlayScene
    {
        [MenuItem("IteraQuest/Create Play Scene")]
        public static void Create()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/IteraQuest.unity");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/IteraQuest.unity", true)
            };
            Debug.Log("Saved Assets/Scenes/IteraQuest.unity — press Play. GameBootstrap will spawn the idle loop.");
        }
    }
}
#endif
