using UnityEngine;

namespace IteraQuest
{
    /// <summary>
    /// Library of predefined haptic patterns for skills and special abilities.
    /// Each skill type has a unique vibration pattern for player feedback.
    /// </summary>
    public static class HapticPatternLibrary
    {
        /// <summary>
        /// Haptic pattern for Active Skills (Level 10+)
        /// Medium-intensity quick pulse with a follow-up tap
        /// </summary>
        public static void PlayActiveSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayActiveSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for AOE Skills (Level 20+)
        /// Radial expansion effect - starting center, expanding outward
        /// </summary>
        public static void PlayAoeSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayAoeSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for Ultimate Skills (Level 30+)
        /// Powerful charging sequence building to intense peak
        /// </summary>
        public static void PlayUltimateSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayUltimateSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for Warrior-specific skills
        /// Deep, strong rumble emphasizing power
        /// </summary>
        public static void PlayWarriorSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayWarriorSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for Mage-specific skills
        /// Crisp, high-frequency pulses emphasizing energy
        /// </summary>
        public static void PlayMageSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayMageSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for Monk-specific skills
        /// Rhythmic rapid pulses emphasizing precision and speed
        /// </summary>
        public static void PlayMonkSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayMonkSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for Archer-specific skills
        /// Precise, calibrated pulses emphasizing accuracy
        /// </summary>
        public static void PlayArcherSkillPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayArcherSkillVibration();
        }

        /// <summary>
        /// Haptic pattern for ability cooldown ready
        /// Double pulse indicating ability is available
        /// </summary>
        public static void PlayAbilityCooldownReadyPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayCooldownReadyVibration();
        }

        /// <summary>
        /// Haptic pattern for ability cooldown active
        /// Fading pulse indicating ability is on cooldown
        /// </summary>
        public static void PlayAbilityCooldownActivePattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayCooldownActiveVibration();
        }

        /// <summary>
        /// Haptic pattern for buff/status effect applied
        /// Ascending intensity indicating positive effect
        /// </summary>
        public static void PlayBuffAppliedPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayBuffAppliedVibration();
        }

        /// <summary>
        /// Haptic pattern for debuff/status effect applied
        /// Descending intensity indicating negative effect
        /// </summary>
        public static void PlayDebuffAppliedPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayDebuffAppliedVibration();
        }

        /// <summary>
        /// Haptic pattern for shield/protection ability
        /// Defensive pulse emphasizing defense
        /// </summary>
        public static void PlayShieldAbilityPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayShieldAbilityVibration();
        }

        /// <summary>
        /// Haptic pattern for healing ability
        /// Gentle ascending pulses indicating restoration
        /// </summary>
        public static void PlayHealingAbilityPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayHealingAbilityVibration();
        }

        /// <summary>
        /// Haptic pattern for crowd control ability (stun, freeze, etc.)
        /// Inhibiting pulse sequence
        /// </summary>
        public static void PlayCrowdControlPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayCrowdControlVibration();
        }

        /// <summary>
        /// Haptic pattern for projectile launch
        /// Sharp, directional pulse
        /// </summary>
        public static void PlayProjectileLaunchPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackManager.PlayMediumPulse();
        }

        /// <summary>
        /// Haptic pattern for area blast/explosion
        /// Large impact with spreading shockwave sensation
        /// </summary>
        public static void PlayBlastExplosionPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayBlastExplosionVibration();
        }

        /// <summary>
        /// Haptic pattern for mana drain/resource depletion
        /// Fading pulse indicating resource loss
        /// </summary>
        public static void PlayManaDepletion()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackManager.PlayRumble(0.4f, 0.2f, 0.15f);
        }

        /// <summary>
        /// Haptic pattern for mana insufficient (can't cast)
        /// Three rapid taps indicating inability to act
        /// </summary>
        public static void PlayManaInsufficientPattern()
        {
            if (!HapticFeedbackManager.IsHapticAvailable()) return;
            HapticFeedbackCoroutineRunner.Instance.PlayManaInsufficientVibration();
        }
    }
}
