using System;
using UnityEngine;

namespace IteraQuest
{
    public class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        public GameLanguage Language = GameLanguage.TH;
        public PlayState State = PlayState.CharacterSelect;
        public HeroClass SelectedClass = HeroClass.Warrior;
        public HeroGender SelectedGender = HeroGender.Male;
        public DifficultyTier Difficulty = DifficultyTier.Normal;
        public int Stage = 1;
        public int NewGamePlus;
        public int MonstersKilled;
        public int MonstersRequired = 10;
        public bool AutoChallengeBoss = true;
        public bool HasSeenBossIntro;
        public int Gold;
        public int IronScraps;
        public int SoulCrystals;
        public float UpgradeDust;
        public int PrestigePoints;
        public int LoadedLevel = 1;
        public float LoadedExp;
        public DateTime LastSaveUtc = DateTime.UtcNow;

        public PlayerCharacter Player { get; set; }
        public InventoryService Inventory { get; private set; }
        public StageDirector StageDirector { get; set; }
        public HudController Hud { get; set; }

        public event Action StateChanged;

        public float DifficultyMultiplier
        {
            get
            {
                float ng = 1f + NewGamePlus * 0.55f;
                float tier = Difficulty == DifficultyTier.Hell ? 2.4f : Difficulty == DifficultyTier.Nightmare ? 1.6f : 1f;
                return ng * tier;
            }
        }

        public float StageThemeHue => (Stage - 1) / 10f;

        public Color GroundColor
        {
            get
            {
                switch (Stage)
                {
                    case 1: return new Color(0.18f, 0.42f, 0.16f);
                    case 9: return new Color(0.45f, 0.16f, 0.08f);
                    case 10: return new Color(0.22f, 0.18f, 0.28f);
                    default: return Color.HSVToRGB(StageThemeHue, 0.45f, 0.35f);
                }
            }
        }

        public string BossName
        {
            get
            {
                if (Stage == 1) return "Elder Treant";
                if (Stage == 9) return "Lava Heart Golem";
                return $"Stage {Stage} Overlord";
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Inventory = gameObject.AddComponent<InventoryService>();
        }

        public void SetState(PlayState next)
        {
            State = next;
            StateChanged?.Invoke();
        }

        public void BeginRun()
        {
            MonstersKilled = 0;
            SetState(PlayState.Farming);
            StageDirector?.StartFarming();
        }

        public void OnNormalMonsterKilled()
        {
            if (State != PlayState.Farming) return;
            MonstersKilled++;
            if (MonstersKilled >= MonstersRequired)
            {
                SetState(PlayState.BossReady);
                if (AutoChallengeBoss)
                    StartBoss();
            }
        }

        public void StartBoss()
        {
            SetState(PlayState.BossFight);
            StageDirector?.SpawnBoss();
        }

        public void OnBossDefeated()
        {
            SoulCrystals++;
            HasSeenBossIntro = true;
            if (Stage >= 10)
            {
                Stage = 1;
                NewGamePlus++;
                if (NewGamePlus == 1) Difficulty = DifficultyTier.Nightmare;
                if (NewGamePlus >= 2) Difficulty = DifficultyTier.Hell;
            }
            else
            {
                Stage++;
            }
            MonstersKilled = 0;
            SetState(PlayState.Farming);
            StageDirector?.ApplyStageVisuals();
            StageDirector?.StartFarming();
        }

        public void OnPlayerDefeated()
        {
            if (Player?.Weapon != null)
                Player.Weapon.durability = Mathf.Max(0f, Player.Weapon.durability - 10f);
            AutoChallengeBoss = false;
            if (State == PlayState.BossFight)
            {
                SetState(PlayState.DefeatChoice);
                StageDirector?.ClearCombatants();
            }
            else
            {
                Player?.Revive();
            }
        }

        public void RetreatToFarm()
        {
            if (Stage > 1) Stage--;
            MonstersKilled = 0;
            Player?.Revive();
            SetState(PlayState.Farming);
            StageDirector?.ApplyStageVisuals();
            StageDirector?.StartFarming();
        }

        public void RetryBoss()
        {
            Player?.Revive();
            StartBoss();
        }

        public int RequiredExp(int level)
        {
            return level <= 20 ? 80 + level * 8 : level * 55;
        }
    }
}
