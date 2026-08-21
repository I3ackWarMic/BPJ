using UnityEngine;

namespace IteraQuest
{
    public class SkillCaster : MonoBehaviour
    {
        private PlayerCharacter _player;
        private float _activeCd;
        private float _aoeCd;
        private float _ultCd;
        private float _buffTimer;

        private void Awake() => _player = GetComponent<PlayerCharacter>();

        public void TickAuto(MonsterActor target)
        {
            if (_player.Level >= 10) TryActive(target);
            if (_player.Level >= 20) TryAoe(target);
            if (_player.Level >= 30) TryUlt(target);
            if (_buffTimer > 0f) _buffTimer -= Time.deltaTime;
        }

        private void TryActive(MonsterActor target)
        {
            _activeCd -= Time.deltaTime;
            if (_activeCd > 0f || _player.Mana < 18f)
            {
                if (_activeCd > 0f && _activeCd < 5f && _activeCd % 1f < Time.deltaTime)
                    HapticPatternLibrary.PlayAbilityCooldownActivePattern();
                return;
            }

            _player.Mana -= 18f;
            _activeCd = 5f;

            // Play haptic feedback for active skill
            HapticPatternLibrary.PlayActiveSkillPattern();

            switch (_player.Class)
            {
                case HeroClass.Warrior:
                    target.TakeDamage(_player.OutgoingDamage * 1.8f, true, _player.transform.position);
                    target.ApplyStatus(StatusEffect.Stun, 1.5f);
                    HapticPatternLibrary.PlayWarriorSkillPattern();
                    HapticPatternLibrary.PlayCrowdControlPattern(); // Stun effect
                    break;
                case HeroClass.Mage:
                    Projectile.Fire(_player.transform.position + Vector3.up, target, _player.OutgoingDamage * 2.1f, new Color(1f, 0.4f, 0.1f), StatusEffect.Burn);
                    HapticPatternLibrary.PlayMageSkillPattern();
                    HapticPatternLibrary.PlayProjectileLaunchPattern();
                    break;
                case HeroClass.Monk:
                    target.TakeDamage(_player.OutgoingDamage * 1.6f, true, _player.transform.position);
                    _player.Heal(_player.OutgoingDamage * 0.35f);
                    HapticPatternLibrary.PlayMonkSkillPattern();
                    HapticPatternLibrary.PlayHealingAbilityPattern();
                    break;
                default:
                    Projectile.Fire(_player.transform.position + Vector3.up, target, _player.OutgoingDamage * 1.4f, new Color(0.3f, 0.9f, 0.3f), StatusEffect.Poison);
                    HapticPatternLibrary.PlayArcherSkillPattern();
                    HapticPatternLibrary.PlayProjectileLaunchPattern();
                    break;
            }
        }

        private void TryAoe(MonsterActor target)
        {
            _aoeCd -= Time.deltaTime;
            if (_aoeCd > 0f || _player.Mana < 28f)
            {
                if (_aoeCd > 0f && _aoeCd < 8f && _aoeCd % 2f < Time.deltaTime)
                    HapticPatternLibrary.PlayAbilityCooldownActivePattern();
                return;
            }

            _player.Mana -= 28f;
            _aoeCd = 8f;

            // Play haptic feedback for AOE skill
            HapticPatternLibrary.PlayAoeSkillPattern();

            switch (_player.Class)
            {
                case HeroClass.Warrior:
                    Blast(_player.transform.position, 4.2f, _player.OutgoingDamage * 1.1f, StatusEffect.None);
                    HapticPatternLibrary.PlayWarriorSkillPattern();
                    HapticPatternLibrary.PlayBlastExplosionPattern();
                    break;
                case HeroClass.Mage:
                    Blast(_player.transform.position, 5f, _player.OutgoingDamage * 0.7f, StatusEffect.Freeze);
                    HapticPatternLibrary.PlayMageSkillPattern();
                    HapticPatternLibrary.PlayBlastExplosionPattern();
                    HapticPatternLibrary.PlayCrowdControlPattern(); // Freeze effect
                    break;
                case HeroClass.Monk:
                    _buffTimer = 6f;
                    _player.AttackInterval = Mathf.Max(0.18f, _player.AttackInterval * 0.7f);
                    HapticPatternLibrary.PlayMonkSkillPattern();
                    HapticPatternLibrary.PlayBuffAppliedPattern(); // Speed buff
                    break;
                default:
                    FanShots(target);
                    HapticPatternLibrary.PlayArcherSkillPattern();
                    HapticPatternLibrary.PlayBlastExplosionPattern();
                    break;
            }
        }

        private void TryUlt(MonsterActor target)
        {
            _ultCd -= Time.deltaTime;
            if (_ultCd > 0f || _player.Mana < 45f)
            {
                if (_ultCd > 0f && _ultCd < 16f && _ultCd % 4f < Time.deltaTime)
                    HapticPatternLibrary.PlayAbilityCooldownActivePattern();
                return;
            }

            _player.Mana -= 45f;
            _ultCd = 16f;

            // Play haptic feedback for ultimate skill
            HapticPatternLibrary.PlayUltimateSkillPattern();

            switch (_player.Class)
            {
                case HeroClass.Warrior:
                    ThornsAura aura = _player.GetComponent<ThornsAura>() ?? _player.gameObject.AddComponent<ThornsAura>();
                    aura.Activate(8f, 0.35f);
                    HapticPatternLibrary.PlayWarriorSkillPattern();
                    HapticPatternLibrary.PlayShieldAbilityPattern(); // Defense buff
                    break;
                case HeroClass.Mage:
                    Blast(target.transform.position, 6f, _player.OutgoingDamage * 3.2f, StatusEffect.Burn);
                    CombatVfx.SpawnMeteor(target.transform.position);
                    HapticPatternLibrary.PlayMageSkillPattern();
                    HapticPatternLibrary.PlayBlastExplosionPattern();
                    break;
                case HeroClass.Monk:
                    target.TakeDamage(_player.OutgoingDamage * 4.5f, true, _player.transform.position);
                    HapticPatternLibrary.PlayMonkSkillPattern();
                    HapticFeedbackManager.PlayDoubleTap(); // Ultimate impact
                    break;
                default:
                    Blast(target.transform.position, 5.5f, _player.OutgoingDamage * 2.4f, StatusEffect.Poison);
                    HapticPatternLibrary.PlayArcherSkillPattern();
                    HapticPatternLibrary.PlayBlastExplosionPattern();
                    break;
            }
        }

        private void Blast(Vector3 origin, float radius, float damage, StatusEffect effect)
        {
            foreach (MonsterActor monster in StageDirector.AllMonsters())
            {
                if (monster == null) continue;
                if (Vector3.Distance(origin, monster.transform.position) <= radius)
                {
                    monster.TakeDamage(damage, false, origin);
                    if (effect != StatusEffect.None) monster.ApplyStatus(effect, 2.2f);
                }
            }
        }

        private void FanShots(MonsterActor primary)
        {
            foreach (MonsterActor monster in StageDirector.AllMonsters())
            {
                if (monster == null) continue;
                Vector3 dir = (monster.transform.position - _player.transform.position).normalized;
                if (Vector3.Angle(_player.transform.forward, dir) < 50f)
                    Projectile.Fire(_player.transform.position + Vector3.up, monster, _player.OutgoingDamage * 0.85f, Color.white, StatusEffect.None);
            }
            if (primary != null)
                Projectile.Fire(_player.transform.position + Vector3.up, primary, _player.OutgoingDamage, Color.white, StatusEffect.None);
        }
    }

    public class ThornsAura : MonoBehaviour
    {
        private float _timer;
        private float _reflect;

        public void Activate(float duration, float reflect)
        {
            _timer = duration;
            _reflect = reflect;
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f) Destroy(this);
        }

        public float Reflect => _timer > 0f ? _reflect : 0f;
    }
}
