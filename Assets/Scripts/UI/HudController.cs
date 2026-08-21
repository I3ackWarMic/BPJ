using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace IteraQuest
{
    public class HudController : MonoBehaviour
    {
        private Text _stats;
        private Text _loot;
        private Text _alert;
        private GameObject _selectRoot;
        private GameObject _defeatRoot;
        private GameObject _bossReadyRoot;
        private Slider _hp;
        private Slider _mana;
        private Slider _durability;
        private Image _durabilityFill;
        private Button _currentSelectedButton;
        private float _menuNavigationCooldown;

        public void Build(Transform canvas)
        {
            Image topBar = UiFactory.Panel(canvas, "TopBar", new Vector2(0f, 320f), new Vector2(900f, 72f), new Color(0.16f, 0.1f, 0.06f, 0.88f));
            topBar.gameObject.AddComponent<Outline>().effectColor = new Color(0.55f, 0.4f, 0.22f);
            _stats = UiFactory.Label(topBar.transform, "Stats", Vector2.zero, new Vector2(860f, 64f), 18, TextAnchor.MiddleLeft);

            Image lootPanel = UiFactory.Panel(canvas, "LootFeed", new Vector2(-520f, 40f), new Vector2(280f, 220f), new Color(0.12f, 0.12f, 0.12f, 0.55f));
            _loot = UiFactory.Label(lootPanel.transform, "LootText", Vector2.zero, new Vector2(260f, 200f), 14, TextAnchor.UpperLeft);
            LootTicker.Bind(_loot);

            _alert = UiFactory.Label(canvas, "Alert", new Vector2(-520f, 180f), new Vector2(280f, 40f), 16, TextAnchor.MiddleLeft);

            _hp = MakeBar(canvas, "HpBar", new Vector2(0f, -320f), new Color(0.7f, 0.15f, 0.15f));
            _mana = MakeBar(canvas, "ManaBar", new Vector2(0f, -348f), new Color(0.2f, 0.35f, 0.85f));
            _durability = MakeBar(canvas, "DurBar", new Vector2(0f, -376f), Color.green);
            _durabilityFill = _durability.fillRect.GetComponent<Image>();

            UiFactory.MakeButton(canvas, "Repair", "Repair (Gold/Scraps)", new Vector2(430f, -250f), new Vector2(220f, 40f), () => GameSession.Instance.Player.RepairWeapon(false));
            UiFactory.MakeButton(canvas, "RepairBroken", "Repair Broken (Crystal)", new Vector2(430f, -300f), new Vector2(220f, 40f), () => GameSession.Instance.Player.RepairWeapon(true));
            UiFactory.MakeButton(canvas, "Salvage", "Salvage Commons", new Vector2(430f, -350f), new Vector2(220f, 40f), () => GameSession.Instance.Inventory.SalvageAllCommon());
            UiFactory.MakeButton(canvas, "Prestige", Localization.T("ui.prestige"), new Vector2(430f, -400f), new Vector2(220f, 40f), Prestige);

            BuildSelect(canvas);
            BuildDefeat(canvas);
            BuildBossReady(canvas);
        }

        private Slider MakeBar(Transform parent, string name, Vector2 pos, Color fill)
        {
            Image bg = UiFactory.Panel(parent, name, pos, new Vector2(420f, 18f), new Color(0.1f, 0.1f, 0.1f, 0.8f));
            Slider slider = bg.gameObject.AddComponent<Slider>();
            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(bg.transform, false);
            Image fillImage = fillGo.AddComponent<Image>();
            fillImage.color = fill;
            RectTransform fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            slider.fillRect = fillRect;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        private void BuildSelect(Transform canvas)
        {
            _selectRoot = UiFactory.Panel(canvas, "Select", Vector2.zero, new Vector2(720f, 460f), new Color(0.14f, 0.09f, 0.05f, 0.96f)).gameObject;
            _selectRoot.AddComponent<Outline>().effectColor = new Color(0.7f, 0.55f, 0.28f);
            UiFactory.Label(_selectRoot.transform, "Title", new Vector2(0f, 190f), new Vector2(680f, 40f), 28, TextAnchor.MiddleCenter).text = Localization.T("game.title");
            UiFactory.Label(_selectRoot.transform, "Sub", new Vector2(0f, 150f), new Vector2(680f, 30f), 18, TextAnchor.MiddleCenter).text = Localization.T("ui.select");

            float x = -240f;
            foreach (HeroClass heroClass in new[] { HeroClass.Warrior, HeroClass.Mage, HeroClass.Monk, HeroClass.Archer })
            {
                HeroClass captured = heroClass;
                UiFactory.MakeButton(_selectRoot.transform, heroClass.ToString(), Localization.ClassName(heroClass), new Vector2(x, 40f), new Vector2(140f, 48f), () => GameSession.Instance.SelectedClass = captured);
                x += 160f;
            }
            UiFactory.MakeButton(_selectRoot.transform, "Male", Localization.T("ui.male"), new Vector2(-90f, -40f), new Vector2(150f, 40f), () => GameSession.Instance.SelectedGender = HeroGender.Male);
            UiFactory.MakeButton(_selectRoot.transform, "Female", Localization.T("ui.female"), new Vector2(90f, -40f), new Vector2(150f, 40f), () => GameSession.Instance.SelectedGender = HeroGender.Female);

            x = -250f;
            foreach (GameLanguage language in new[] { GameLanguage.EN, GameLanguage.TH, GameLanguage.CN, GameLanguage.KR, GameLanguage.DE, GameLanguage.JP })
            {
                GameLanguage captured = language;
                UiFactory.MakeButton(_selectRoot.transform, language.ToString(), language.ToString(), new Vector2(x, -100f), new Vector2(70f, 32f), () =>
                {
                    GameSession.Instance.Language = captured;
                });
                x += 85f;
            }

            UiFactory.MakeButton(_selectRoot.transform, "Start", Localization.T("ui.start"), new Vector2(0f, -170f), new Vector2(260f, 52f), () => GameBootstrap.SpawnHeroAndStart());
        }

        private void BuildDefeat(Transform canvas)
        {
            _defeatRoot = UiFactory.Panel(canvas, "Defeat", Vector2.zero, new Vector2(520f, 240f), new Color(0.12f, 0.07f, 0.07f, 0.95f)).gameObject;
            UiFactory.Label(_defeatRoot.transform, "Msg", new Vector2(0f, 70f), new Vector2(480f, 40f), 22, TextAnchor.MiddleCenter).text = "Boss won this round";
            UiFactory.MakeButton(_defeatRoot.transform, "Retry", Localization.T("ui.retry"), new Vector2(-110f, -40f), new Vector2(200f, 44f), () => GameSession.Instance.RetryBoss());
            UiFactory.MakeButton(_defeatRoot.transform, "Retreat", Localization.T("ui.retreat"), new Vector2(110f, -40f), new Vector2(200f, 44f), () => GameSession.Instance.RetreatToFarm());
            _defeatRoot.SetActive(false);
        }

        private void BuildBossReady(Transform canvas)
        {
            _bossReadyRoot = new GameObject("BossReady");
            _bossReadyRoot.transform.SetParent(canvas, false);
            UiFactory.MakeButton(_bossReadyRoot.transform, "Challenge", Localization.T("ui.challenge"), new Vector2(0f, 250f), new Vector2(240f, 48f), () => GameSession.Instance.StartBoss());
            UiFactory.MakeButton(_bossReadyRoot.transform, "Auto", Localization.T("ui.auto.boss"), new Vector2(0f, 195f), new Vector2(240f, 36f), () =>
            {
                GameSession.Instance.AutoChallengeBoss = !GameSession.Instance.AutoChallengeBoss;
            });
            _bossReadyRoot.SetActive(false);
        }

        private void Prestige()
        {
            GameSession session = GameSession.Instance;
            if (session.Player == null || session.Player.Level < 30) return;
            session.PrestigePoints += Mathf.Max(1, session.Player.Level / 20);
            session.Player.Level = 1;
            session.Player.Exp = 0f;
            session.Player.ApplyClassDefaults();
            session.Player.Hp = session.Player.MaxHp;
            session.Stage = 1;
            session.NewGamePlus = 0;
            session.BeginRun();
        }

        private void Update()
        {
            GameSession session = GameSession.Instance;
            if (session == null) return;
            _selectRoot.SetActive(session.State == PlayState.CharacterSelect);
            _defeatRoot.SetActive(session.State == PlayState.DefeatChoice);
            _bossReadyRoot.SetActive(session.State == PlayState.BossReady);
            PlayerCharacter player = session.Player;
            if (player == null) return;
            EquipmentItem weapon = player.Weapon;
            string weaponState = weapon == null ? "-" : weapon.DurabilityPercent > 30f ? "OK" : weapon.DurabilityPercent > 0f ? Localization.T("alert.damaged") : Localization.T("alert.broken");
            _stats.text = $"{Localization.ClassName(player.Class)}  Lv.{player.Level}   Stage {session.Stage}  NG+{session.NewGamePlus}  {session.Difficulty}\n" +
                          $"{Localization.T("ui.gold")}: {session.Gold}   {Localization.T("ui.dust")}: {session.UpgradeDust:0}   Scraps:{session.IronScraps}  Crystal:{session.SoulCrystals}  Kills:{session.MonstersKilled}/{session.MonstersRequired}";
            _alert.text = weaponState;
            _hp.value = player.MaxHp <= 0f ? 0f : player.Hp / player.MaxHp;
            _mana.value = player.MaxMana <= 0f ? 0f : player.Mana / player.MaxMana;
            if (weapon != null)
            {
                _durability.value = weapon.DurabilityPercent / 100f;
                if (_durabilityFill != null)
                    _durabilityFill.color = weapon.DurabilityPercent > 30f ? Color.green : weapon.DurabilityPercent > 0f ? Color.yellow : Color.red;
            }

            // Handle gamepad menu navigation
            HandleGamepadMenuNavigation();
        }

        private void HandleGamepadMenuNavigation()
        {
            if (Gamepad.current == null) return;

            // Update navigation cooldown
            _menuNavigationCooldown -= Time.deltaTime;

            // Get menu navigation input
            Vector2 navInput = GamepadInputHelper.GetMenuNavigationInput();

            // Handle selection press
            if (GamepadInputHelper.IsSelectPressedThisFrame())
            {
                if (_currentSelectedButton != null)
                {
                    HapticFeedbackManager.PlayLightTap(); // Haptic feedback for menu selection
                    _currentSelectedButton.onClick.Invoke();
                }
                return;
            }

            // Handle cancel press
            if (GamepadInputHelper.IsCancelPressedThisFrame())
            {
                HapticFeedbackManager.PlayLightTap(); // Haptic feedback for cancel
                // Can be used for closing menus or going back
                return;
            }

            // Navigate to next/previous button if cooldown expired
            if (_menuNavigationCooldown <= 0f && navInput != Vector2.zero)
            {
                Button nextButton = FindNextButton(_currentSelectedButton, navInput);
                if (nextButton != null)
                {
                    SelectButton(nextButton);
                    HapticFeedbackManager.PlayLightTap(); // Haptic feedback for menu navigation
                    _menuNavigationCooldown = 0.2f; // 200ms cooldown between navigations
                }
            }
        }

        private Button FindNextButton(Button current, Vector2 direction)
        {
            // Get all buttons in the currently active menu
            Button[] allButtons = GetActiveMenuButtons();
            if (allButtons.Length == 0) return null;

            if (current == null)
            {
                // If no button selected, select the first one
                return allButtons[0];
            }

            int currentIndex = System.Array.IndexOf(allButtons, current);
            if (currentIndex < 0) currentIndex = 0;

            // Simple left/right and up/down navigation
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                // Horizontal navigation
                int nextIndex = direction.x > 0 ? (currentIndex + 1) % allButtons.Length : (currentIndex - 1 + allButtons.Length) % allButtons.Length;
                return allButtons[nextIndex];
            }
            else if (Mathf.Abs(direction.y) > 0.1f)
            {
                // Vertical navigation
                int nextIndex = direction.y > 0 ? (currentIndex + 1) % allButtons.Length : (currentIndex - 1 + allButtons.Length) % allButtons.Length;
                return allButtons[nextIndex];
            }

            return current;
        }

        private Button[] GetActiveMenuButtons()
        {
            if (_selectRoot != null && _selectRoot.activeInHierarchy)
                return _selectRoot.GetComponentsInChildren<Button>();
            if (_defeatRoot != null && _defeatRoot.activeInHierarchy)
                return _defeatRoot.GetComponentsInChildren<Button>();
            if (_bossReadyRoot != null && _bossReadyRoot.activeInHierarchy)
                return _bossReadyRoot.GetComponentsInChildren<Button>();

            return System.Array.Empty<Button>();
        }

        private void SelectButton(Button button)
        {
            if (button == null) return;

            _currentSelectedButton = button;

            // Highlight the selected button
            foreach (Button b in GetActiveMenuButtons())
            {
                Outline outline = b.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.enabled = (b == button);
                }
            }
        }
    }
}
