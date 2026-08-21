using UnityEngine;

namespace IteraQuest
{
    public class PlayerCharacter : MonoBehaviour
    {
        public HeroClass Class;
        public HeroGender Gender;
        public int Level = 1;
        public float Exp;
        public float MaxHp = 220f;
        public float Hp = 220f;
        public float MaxMana = 100f;
        public float Mana = 100f;
        public float BaseAttack = 28f;
        public float MoveSpeed = 7f;
        public float AttackRange = 2.4f;
        public float AttackInterval = 0.7f;
        public Renderer BodyRenderer;
        public Renderer GearRenderer;
        public bool PreserveImportedMaterials;
        public bool IsDead => Hp <= 0f;
        public EquipmentItem Weapon => GameSession.Instance != null ? GameSession.Instance.Inventory.Weapon : null;

        private CharacterController _controller;
        private float _attackTimer;
        private float _manaRegenTimer;

        public void Setup(HeroClass heroClass, HeroGender gender)
        {
            Class = heroClass;
            Gender = gender;
            ApplyClassDefaults();
            Hp = MaxHp;
            Mana = MaxMana;
            _controller = GetComponent<CharacterController>();
            RefreshPaperdoll();
        }

        public void ApplyClassDefaults()
        {
            switch (Class)
            {
                case HeroClass.Warrior:
                    MaxHp = 320f;
                    BaseAttack = 34f;
                    AttackRange = 2.6f;
                    AttackInterval = 0.85f;
                    MaxMana = 80f;
                    break;
                case HeroClass.Mage:
                    MaxHp = 180f;
                    BaseAttack = 26f;
                    AttackRange = 9f;
                    AttackInterval = 0.95f;
                    MaxMana = 140f;
                    break;
                case HeroClass.Monk:
                    MaxHp = 240f;
                    BaseAttack = 30f;
                    AttackRange = 2.2f;
                    AttackInterval = 0.42f;
                    MaxMana = 90f;
                    break;
                default:
                    MaxHp = 200f;
                    BaseAttack = 28f;
                    AttackRange = 11f;
                    AttackInterval = 0.55f;
                    MaxMana = 100f;
                    break;
            }
            if (Level >= 5) ApplyPassive();
        }

        public void ApplyPassive()
        {
            switch (Class)
            {
                case HeroClass.Warrior:
                    MaxHp *= 1.12f;
                    break;
                case HeroClass.Mage:
                    break;
                case HeroClass.Monk:
                    break;
                case HeroClass.Archer:
                    AttackRange += 2f;
                    break;
            }
        }

        public float IncomingDamageMultiplier
        {
            get
            {
                float value = 1f;
                if (Class == HeroClass.Warrior && Level >= 5) value *= 0.9f;
                if (GameSession.Instance.Inventory.SetPieces("Dawnbound") >= 4) value *= 0.92f;
                return value;
            }
        }

        public float OutgoingDamage
        {
            get
            {
                InventoryService bag = GameSession.Instance.Inventory;
                float prestige = 1f + GameSession.Instance.PrestigePoints * 0.04f;
                float gear = bag.GearPower;
                float critChance = 0.08f + bag.SubStat("critRate") + (Class == HeroClass.Monk && Level >= 5 ? 0.05f : 0f);
                float critDmg = 1.5f + bag.SubStat("critDamage");
                float roll = Random.value < critChance ? critDmg : 1f;
                return (BaseAttack + Level * 3.2f + gear) * (Weapon != null ? Weapon.DamageMultiplier : 1f) * prestige * roll;
            }
        }

        public float AttackSpeed
        {
            get
            {
                float bonus = GameSession.Instance.Inventory.SubStat("atkSpeed");
                return AttackInterval / (1f + bonus);
            }
        }

        public float LifeSteal => GameSession.Instance.Inventory.SubStat("lifeSteal") + (Class == HeroClass.Monk ? 0.04f : 0f);

        private void Update()
        {
            if (GameSession.Instance == null || GameSession.Instance.State == PlayState.CharacterSelect || IsDead)
                return;

            HandleMove();
            RegenMana();
            AutoCombat();
        }

        private void HandleMove()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = Vector3.Scale(cam.forward, new Vector3(1f, 0f, 1f)).normalized;
            Vector3 right = Vector3.Scale(cam.right, new Vector3(1f, 0f, 1f)).normalized;
            Vector3 wish = (forward * input.z + right * input.x).normalized;
            if (wish.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(wish), Time.deltaTime * 12f);
            if (_controller != null)
                _controller.SimpleMove(wish * MoveSpeed);
        }

        private void RegenMana()
        {
            float rate = Class == HeroClass.Mage && Level >= 5 ? 18f : 10f;
            Mana = Mathf.Min(MaxMana, Mana + rate * Time.deltaTime);
        }

        private void AutoCombat()
        {
            MonsterActor target = StageDirector.FindNearestEnemy(transform.position, AttackRange + 8f);
            if (target == null) return;
            Vector3 to = target.transform.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), Time.deltaTime * 8f);

            GetComponent<SkillCaster>()?.TickAuto(target);

            _attackTimer -= Time.deltaTime;
            if (_attackTimer > 0f) return;
            if (Vector3.Distance(transform.position, target.transform.position) > AttackRange) return;
            _attackTimer = AttackSpeed;
            DealHit(target, OutgoingDamage, false);
            TickWeaponWear();
        }

        public void DealHit(MonsterActor target, float damage, bool isSkill)
        {
            bool crit = Random.value < 0.12f + GameSession.Instance.Inventory.SubStat("critRate");
            target.TakeDamage(damage, crit, transform.position);
            float heal = damage * LifeSteal;
            if (heal > 0f) Heal(heal);
            CombatVfx.SpawnSlash(transform.position + transform.forward * 1.2f, Class);

            // Haptic feedback for successful hit
            if (crit)
                HapticFeedbackManager.PlayDoubleTap(); // Strong feedback for critical hit
            else
                HapticFeedbackManager.PlayMediumPulse(); // Medium feedback for normal hit
        }

        public void TakeDamage(float amount)
        {
            if (IsDead) return;
            Hp -= amount * IncomingDamageMultiplier;
            FloatingText.Spawn(transform.position + Vector3.up * 2.2f, Mathf.RoundToInt(amount).ToString(), new Color(1f, 0.45f, 0.45f), false);
            if (Weapon != null && GameSession.Instance.Difficulty == DifficultyTier.Hell && Random.value < 0.08f)
                Weapon.durability = Mathf.Max(0f, Weapon.durability - 0.4f);

            // Haptic feedback for taking damage
            float healthPercent = MaxHp > 0 ? Hp / MaxHp : 0f;
            if (healthPercent < 0.2f)
                HapticFeedbackManager.PlayStrongImpact(); // Strong feedback when critical health
            else
                HapticFeedbackManager.PlayMediumPulse(); // Medium feedback for normal damage

            if (Hp <= 0f)
            {
                Hp = 0f;
                HapticFeedbackManager.PlayFailurePattern(); // Failure pattern on death
                GameSession.Instance.OnPlayerDefeated();
            }
        }

        public void Heal(float amount)
        {
            Hp = Mathf.Min(MaxHp, Hp + amount);
        }

        public void GainExp(float amount)
        {
            Exp += amount;
            while (Level < 100 && Exp >= GameSession.Instance.RequiredExp(Level))
            {
                Exp -= GameSession.Instance.RequiredExp(Level);
                Level++;
                MaxHp += Class == HeroClass.Warrior ? 18f : 12f;
                MaxMana += 6f;
                Hp = MaxHp;
                Mana = MaxMana;
                if (Level == 5) ApplyPassive();
                FloatingText.Spawn(transform.position + Vector3.up * 2.6f, $"LV {Level}", Color.yellow, true);

                // Haptic feedback for level up
                HapticFeedbackManager.PlaySuccessPattern();
            }
        }

        public void Revive()
        {
            Hp = MaxHp * 0.7f;
            Mana = MaxMana;
            transform.position = Vector3.zero;
        }

        public void TickWeaponWear()
        {
            if (Weapon == null) return;
            if (GameSession.Instance.Difficulty != DifficultyTier.Normal && Random.value < 0.12f)
                Weapon.durability = Mathf.Max(0f, Weapon.durability - 0.1f);
        }

        public void RefreshPaperdoll()
        {
            if (PreserveImportedMaterials) return;
            Color body = Gender == HeroGender.Female ? new Color(0.95f, 0.78f, 0.72f) : new Color(0.82f, 0.64f, 0.5f);
            if (BodyRenderer != null) BodyRenderer.material.color = body;
            Color gear = ClassColor();
            EquipmentItem weapon = Weapon;
            if (weapon != null) gear = Color.Lerp(gear, weapon.FrameColor, 0.65f);
            if (GearRenderer != null) GearRenderer.material.color = gear;
        }

        public Color ClassColor()
        {
            switch (Class)
            {
                case HeroClass.Warrior: return new Color(0.55f, 0.2f, 0.18f);
                case HeroClass.Mage: return new Color(0.28f, 0.35f, 0.82f);
                case HeroClass.Monk: return new Color(0.9f, 0.82f, 0.45f);
                default: return new Color(0.25f, 0.62f, 0.32f);
            }
        }

        public void RepairWeapon(bool brokenRepair)
        {
            if (Weapon == null) return;
            if (brokenRepair)
            {
                if (GameSession.Instance.SoulCrystals <= 0) return;
                GameSession.Instance.SoulCrystals--;
            }
            else
            {
                int cost = 20;
                if (GameSession.Instance.Gold < cost && GameSession.Instance.IronScraps < 5) return;
                if (GameSession.Instance.IronScraps >= 5) GameSession.Instance.IronScraps -= 5;
                else GameSession.Instance.Gold -= cost;
            }
            Weapon.durability = Weapon.maxDurability;
        }
    }
}
