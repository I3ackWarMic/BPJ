using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace IteraQuest.EditorTools
{
    public class WarriorModelSetup : AssetPostprocessor
    {
        private const string CharacterPath = "Assets/Resources/Characters/Warrior/Warrior.fbx";
        private const string WalkPath = "Assets/Resources/Characters/Warrior/WarriorWalk.fbx";
        private const string ControllerPath = "Assets/Resources/Characters/Warrior/WarriorAnimator.controller";

        private void OnPreprocessModel()
        {
            if (!assetPath.Replace('\\', '/').Contains("Resources/Characters/Warrior/")) return;

            ModelImporter importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Humanoid;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importLights = false;
            importer.importCameras = false;
            importer.importAnimation = assetPath.Replace('\\', '/').EndsWith("WarriorWalk.fbx");
        }

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            bool touched = imported.Any(path => path.Replace('\\', '/').Contains("Resources/Characters/Warrior/"));
            if (!touched) return;
            EnsureAnimatorController();
        }

        [MenuItem("IteraQuest/Setup Warrior Animator")]
        public static void EnsureAnimatorController()
        {
            AnimationClip walkClip = LoadFirstClip(WalkPath);
            if (walkClip == null) return;

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            if (controller.parameters.All(parameter => parameter.name != "Speed"))
                controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState locomotion = machine.states.Select(state => state.state).FirstOrDefault(state => state.name == "Locomotion");
            if (locomotion == null)
            {
                locomotion = machine.AddState("Locomotion");
                machine.defaultState = locomotion;
            }

            BlendTree tree = locomotion.motion as BlendTree;
            if (tree == null)
            {
                tree = new BlendTree
                {
                    name = "WarriorMove",
                    blendType = BlendTreeType.Simple1D,
                    blendParameter = "Speed",
                    useAutomaticThresholds = false
                };
                AssetDatabase.AddObjectToAsset(tree, controller);
                locomotion.motion = tree;
            }

            tree.blendParameter = "Speed";
            tree.children = new[]
            {
                new ChildMotion { motion = walkClip, threshold = 0f, timeScale = 0f },
                new ChildMotion { motion = walkClip, threshold = 0.2f, timeScale = 1f }
            };
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }

        private static AnimationClip LoadFirstClip(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<AnimationClip>()
                .FirstOrDefault(clip => !clip.name.StartsWith("__preview"));
        }
    }
}
