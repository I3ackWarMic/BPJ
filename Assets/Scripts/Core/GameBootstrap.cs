using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IteraQuest
{
    public class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBoot()
        {
            if (FindFirstObjectByType<GameSession>() != null) return;
            GameObject root = new GameObject("IteraQuest");
            root.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            BuildWorld();
        }

        private void BuildWorld()
        {
            GameObject sessionGo = new GameObject("GameSession");
            GameSession session = sessionGo.AddComponent<GameSession>();
            sessionGo.AddComponent<JsonSaveService>();

            RenderSettings.ambientLight = new Color(0.35f, 0.32f, 0.28f);
            GameObject lightGo = new GameObject("Sun");
            Light sun = lightGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            lightGo.transform.rotation = Quaternion.Euler(50f, 40f, 0f);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.GetComponent<Renderer>().material.color = session.GroundColor;

            GameObject directorGo = new GameObject("StageDirector");
            StageDirector director = directorGo.AddComponent<StageDirector>();
            director.Ground = ground.transform;
            director.Sun = sun;
            session.StageDirector = director;

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camera = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.35f, 0.55f, 0.75f);
            camera.fieldOfView = 60f;
            camera.gameObject.AddComponent<ThirdPersonOrbitCamera>();

            Canvas canvas = CreateCanvas();
            HudController hud = canvas.gameObject.AddComponent<HudController>();
            hud.Build(canvas.transform);
            session.Hud = hud;
            EnsureEventSystem();
        }

        public static void SpawnHeroAndStart()
        {
            GameSession session = GameSession.Instance;
            if (session.Player != null)
                Destroy(session.Player.gameObject);

            GameObject hero = new GameObject("Hero");
            hero.transform.position = Vector3.zero;
            CharacterController controller = hero.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.28f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            PlayerCharacter player = hero.AddComponent<PlayerCharacter>();
            if (session.SelectedClass == HeroClass.Warrior)
                AttachWarriorVisual(hero, player);
            else
                AttachPlaceholderVisual(hero, player);
            hero.AddComponent<SkillCaster>();
            player.Setup(session.SelectedClass, session.SelectedGender);
            player.Level = Mathf.Max(1, session.LoadedLevel);
            player.Exp = session.LoadedExp;
            player.ApplyClassDefaults();
            if (player.Level >= 5) player.ApplyPassive();
            player.Hp = player.MaxHp;
            player.Mana = player.MaxMana;
            session.Player = player;
            session.Inventory.TryAdd(StarterWeapon(session.SelectedClass));

            ThirdPersonOrbitCamera orbit = FindFirstObjectByType<ThirdPersonOrbitCamera>();
            if (orbit != null) orbit.Target = hero.transform;

            SpawnCompanion(hero.transform, new Vector3(-1.8f, 1f, -1.2f), new Color(0.7f, 0.7f, 0.75f));
            SpawnCompanion(hero.transform, new Vector3(1.8f, 1f, -1.2f), new Color(0.75f, 0.55f, 0.35f));

            session.BeginRun();
        }

        private static void AttachPlaceholderVisual(GameObject hero, PlayerCharacter player)
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(hero.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            UnityEngine.Object.Destroy(body.GetComponent<Collider>());
            player.BodyRenderer = body.GetComponent<Renderer>();
            GameObject gear = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gear.name = "PaperdollGear";
            gear.transform.SetParent(hero.transform, false);
            gear.transform.localPosition = new Vector3(0.55f, 1.1f, 0.35f);
            gear.transform.localScale = new Vector3(0.15f, 0.8f, 0.15f);
            UnityEngine.Object.Destroy(gear.GetComponent<Collider>());
            player.GearRenderer = gear.GetComponent<Renderer>();
        }

        private static void AttachWarriorVisual(GameObject hero, PlayerCharacter player)
        {
            GameObject source = Resources.Load<GameObject>("Characters/Warrior/Warrior");
            if (source == null)
            {
                AttachPlaceholderVisual(hero, player);
                return;
            }

            GameObject visual = Object.Instantiate(source, hero.transform, false);
            visual.name = "WarriorVisual";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            foreach (Collider collider in visual.GetComponentsInChildren<Collider>())
                UnityEngine.Object.Destroy(collider);

            FitVisualHeight(visual, 1.8f);
            player.PreserveImportedMaterials = true;
            player.BodyRenderer = visual.GetComponentInChildren<SkinnedMeshRenderer>();

            Animator animator = visual.GetComponentInChildren<Animator>();
            RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("Characters/Warrior/WarriorAnimator");
            if (animator != null && controller != null)
                animator.runtimeAnimatorController = controller;

            HeroLocomotion locomotion = hero.AddComponent<HeroLocomotion>();
            locomotion.Animator = animator;
            locomotion.Controller = hero.GetComponent<CharacterController>();
        }

        private static void FitVisualHeight(GameObject visual, float targetHeight)
        {
            Renderer[] renderers = visual.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            if (bounds.size.y < 0.01f) return;
            visual.transform.localScale *= targetHeight / bounds.size.y;

            renderers = visual.GetComponentsInChildren<Renderer>();
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            visual.transform.position += Vector3.up * -bounds.min.y;
        }

        private static EquipmentItem StarterWeapon(HeroClass heroClass)
        {
            return new EquipmentItem
            {
                itemName = "Starter " + heroClass,
                rarity = ItemRarity.Common,
                slot = EquipSlot.Weapon,
                setName = "Wanderer",
                itemLevel = 1,
                mainPower = 18f,
                durability = 100f,
                maxDurability = 100f
            };
        }

        private static void SpawnCompanion(Transform leader, Vector3 pos, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Companion";
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.85f;
            CompanionFighter fighter = go.AddComponent<CompanionFighter>();
            fighter.Bind(leader, color);
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasGo = new GameObject("HUD");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1600f, 900f);
            canvasGo.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }
}
