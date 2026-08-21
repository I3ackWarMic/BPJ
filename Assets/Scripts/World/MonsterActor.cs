using UnityEngine;

namespace IteraQuest
{
    public class MonsterActor : MonoBehaviour
    {
        public bool IsBoss;
        public float MaxHp = 80f;
        public float Hp = 80f;
        public float MoveSpeed = 3.2f;
        public float AttackDamage = 8f;
        public float AttackRange = 1.6f;
        public Renderer Body;
        public StatusEffect CurrentEffect;
        public float EffectTimer;
        public float TelegraphTimer;
        public Vector3 TelegraphDir;
        public bool ChargingSkill;

        private float _attackTimer;
        private float _phaseSkillTimer = 4f;
        private GameObject _telegraph;

        public void Init(bool boss, int stage, float difficulty)
        {
            IsBoss = boss;
            MaxHp = (boss ? 520f : 55f) * (1f + stage * 0.35f) * difficulty;
            Hp = MaxHp;
            AttackDamage = (boss ? 18f : 7f) * (1f + stage * 0.2f) * Mathf.Sqrt(difficulty);
            MoveSpeed = boss ? 2.4f : 3.4f;
            transform.localScale = boss ? Vector3.one * 2.4f : Vector3.one;
            if (Body != null)
                Body.material.color = boss ? new Color(0.7f, 0.15f, 0.1f) : new Color(0.45f, 0.2f, 0.55f);
        }

        private void Update()
        {
            if (GameSession.Instance == null || GameSession.Instance.Player == null || GameSession.Instance.Player.IsDead)
                return;
            TickStatus();
            if (CurrentEffect == StatusEffect.Stun || CurrentEffect == StatusEffect.Freeze) return;

            Transform player = GameSession.Instance.Player.transform;
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;

            if (IsBoss) TickBossSkill(player);

            if (ChargingSkill) return;

            if (toPlayer.magnitude > AttackRange)
            {
                transform.position += toPlayer.normalized * MoveSpeed * Time.deltaTime;
                if (toPlayer.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.LookRotation(toPlayer);
            }
            else
            {
                _attackTimer -= Time.deltaTime;
                if (_attackTimer <= 0f)
                {
                    _attackTimer = IsBoss ? 1.4f : 1.1f;
                    float dmg = AttackDamage;
                    GameSession.Instance.Player.TakeDamage(dmg);
                    ThornsAura thorns = GameSession.Instance.Player.GetComponent<ThornsAura>();
                    if (thorns != null && thorns.Reflect > 0f)
                        TakeDamage(dmg * thorns.Reflect, false, player.position);
                }
            }
        }

        private void TickBossSkill(Transform player)
        {
            _phaseSkillTimer -= Time.deltaTime;
            if (ChargingSkill)
            {
                TelegraphTimer -= Time.deltaTime;
                if (_telegraph != null)
                    _telegraph.transform.position = transform.position + Vector3.up * 0.05f;
                if (TelegraphTimer <= 0f)
                {
                    ChargingSkill = false;
                    if (_telegraph != null) Destroy(_telegraph);
                    if (Vector3.Angle(TelegraphDir, player.position - transform.position) < 35f
                        && Vector3.Distance(transform.position, player.position) < 9f)
                    {
                        GameSession.Instance.Player.TakeDamage(AttackDamage * 2.4f);
                    }
                }
                return;
            }

            if (_phaseSkillTimer > 0f) return;
            float hpRatio = Hp / MaxHp;
            float charge = hpRatio > 0.6f ? 1.4f : hpRatio > 0.3f ? 0.85f : 0.45f;
            _phaseSkillTimer = hpRatio > 0.3f ? 5.5f : 3.6f;
            ChargingSkill = true;
            TelegraphTimer = charge;
            TelegraphDir = (player.position - transform.position).normalized;
            _telegraph = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _telegraph.name = "Telegraph";
            UnityEngine.Object.Destroy(_telegraph.GetComponent<Collider>());
            _telegraph.transform.position = transform.position + TelegraphDir * 4f + Vector3.up * 0.05f;
            _telegraph.transform.rotation = Quaternion.LookRotation(TelegraphDir);
            _telegraph.transform.localScale = new Vector3(1.6f, 0.05f, 8f);
            _telegraph.GetComponent<Renderer>().material.color = new Color(1f, 0.15f, 0.1f, 0.7f);
        }

        private void TickStatus()
        {
            if (CurrentEffect == StatusEffect.None) return;
            EffectTimer -= Time.deltaTime;
            if (CurrentEffect == StatusEffect.Burn || CurrentEffect == StatusEffect.Poison)
                TakeDamage(MaxHp * 0.012f * Time.deltaTime, false, transform.position, false);
            if (EffectTimer <= 0f) CurrentEffect = StatusEffect.None;
        }

        public void ApplyStatus(StatusEffect effect, float duration)
        {
            CurrentEffect = effect;
            EffectTimer = duration;
        }

        public void TakeDamage(float amount, bool crit, Vector3 from, bool showText = true)
        {
            if (Hp <= 0f) return;
            Hp -= amount;
            if (showText)
            {
                Vector3 pos = transform.position + Vector3.up * (IsBoss ? 3.2f : 2f) + transform.right * 0.45f;
                Color color = crit ? new Color(1f, 0.85f, 0.2f) : Color.white;
                FloatingText.Spawn(pos, Mathf.Max(1, Mathf.RoundToInt(amount)).ToString(), color, crit);
            }
            if (Hp <= 0f)
            {
                Hp = 0f;
                Die();
            }
        }

        private void Die()
        {
            GameSession session = GameSession.Instance;
            PlayerCharacter player = session.Player;
            bool boss = IsBoss;
            int gold = DropService.GoldDrop(session.Stage, boss);
            session.Gold += gold;
            session.IronScraps += boss ? 4 : 1;
            player.GainExp(DropService.ExpDrop(session.Stage, boss));
            EquipmentItem loot = DropService.RollItem(session.Stage, session.Difficulty, player.Class, boss);
            session.Inventory.TryAdd(loot);
            LootTicker.Push(loot, gold);
            if (boss) session.OnBossDefeated();
            else session.OnNormalMonsterKilled();
            StageDirector.Unregister(this);
            Destroy(gameObject);
        }
    }
}
