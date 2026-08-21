using UnityEngine;
using UnityEngine.InputSystem;

namespace IteraQuest
{
    /// <summary>
    /// Centralized haptic feedback system for gamepad vibration.
    /// Provides predefined patterns for common game events and custom vibration control.
    /// Supports PS5 DualSense haptic features and standard rumble for all gamepads.
    /// </summary>
    public static class HapticFeedbackManager
    {
        // Haptic pattern durations (in seconds)
        private const float ShortPulseDuration = 0.1f;
        private const float MediumPulseDuration = 0.2f;
        private const float LongPulseDuration = 0.4f;

        /// <summary>
        /// Play a light haptic pulse - suitable for menu selections and minor feedback
        /// </summary>
        public static void PlayLightTap()
        {
            if (Gamepad.current == null) return;
            PlayRumble(0.5f, 0.3f, ShortPulseDuration);
        }

        /// <summary>
        /// Play a medium haptic pulse - suitable for attacks and normal interactions
        /// </summary>
        public static void PlayMediumPulse()
        {
            if (Gamepad.current == null) return;
            PlayRumble(0.8f, 0.6f, MediumPulseDuration);
        }

        /// <summary>
        /// Play a strong haptic pulse - suitable for taking damage or heavy impacts
        /// </summary>
        public static void PlayStrongImpact()
        {
            if (Gamepad.current == null) return;
            PlayRumble(1.0f, 1.0f, MediumPulseDuration);
        }

        /// <summary>
        /// Play a double-tap haptic pattern - suitable for critical hits or boss encounters
        /// </summary>
        public static void PlayDoubleTap()
        {
            if (Gamepad.current == null) return;
            // First tap
            PlayRumble(1.0f, 0.8f, 0.15f);
            // Second tap after short delay
            HapticFeedbackCoroutineRunner.Instance.PlayDelayedRumble(0.2f, 0.8f, 0.6f, 0.15f);
        }

        /// <summary>
        /// Play a rapid vibration pattern - suitable for continuous events like charging
        /// </summary>
        public static void PlayRapidVibration(float duration = 0.3f)
        {
            if (Gamepad.current == null) return;
            HapticFeedbackCoroutineRunner.Instance.PlayRapidVibration(duration);
        }

        /// <summary>
        /// Play an ascending vibration pattern - suitable for success or level up
        /// </summary>
        public static void PlaySuccessPattern()
        {
            if (Gamepad.current == null) return;
            HapticFeedbackCoroutineRunner.Instance.PlayAscendingVibration();
        }

        /// <summary>
        /// Play a descending vibration pattern - suitable for failure or damage
        /// </summary>
        public static void PlayFailurePattern()
        {
            if (Gamepad.current == null) return;
            HapticFeedbackCoroutineRunner.Instance.PlayDescendingVibration();
        }

        /// <summary>
        /// Play custom rumble feedback with specified parameters
        /// </summary>
        /// <param name="lowFrequency">Low frequency motor intensity (0-1)</param>
        /// <param name="highFrequency">High frequency motor intensity (0-1)</param>
        /// <param name="duration">Duration of rumble in seconds</param>
        public static void PlayRumble(float lowFrequency, float highFrequency, float duration)
        {
            if (Gamepad.current == null) return;
            Gamepad.current.SetMotorSpeeds(
                Mathf.Clamp01(lowFrequency),
                Mathf.Clamp01(highFrequency)
            );
            HapticFeedbackCoroutineRunner.Instance.StopRumbleAfterDelay(duration);
        }

        /// <summary>
        /// Stop all haptic feedback immediately
        /// </summary>
        public static void Stop()
        {
            if (Gamepad.current == null) return;
            Gamepad.current.SetMotorSpeeds(0f, 0f);
            HapticFeedbackCoroutineRunner.Instance.StopAllCoroutines();
        }

        /// <summary>
        /// Check if gamepad is connected and supports haptic feedback
        /// </summary>
        public static bool IsHapticAvailable()
        {
            return Gamepad.current != null;
        }
    }

    /// <summary>
    /// Helper class to manage coroutines for complex haptic patterns.
    /// Provides singleton pattern for MonoBehaviour coroutine support.
    /// </summary>
    public class HapticFeedbackCoroutineRunner : MonoBehaviour
    {
        private static HapticFeedbackCoroutineRunner _instance;

        public static HapticFeedbackCoroutineRunner Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("HapticFeedbackCoroutineRunner");
                    _instance = go.AddComponent<HapticFeedbackCoroutineRunner>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Play rumble after a delay
        /// </summary>
        public void PlayDelayedRumble(float delay, float lowFreq, float highFreq, float duration)
        {
            StartCoroutine(DelayedRumbleCoroutine(delay, lowFreq, highFreq, duration));
        }

        /// <summary>
        /// Play rapid vibration pattern
        /// </summary>
        public void PlayRapidVibration(float totalDuration)
        {
            StartCoroutine(RapidVibrationCoroutine(totalDuration));
        }

        /// <summary>
        /// Play ascending vibration pattern
        /// </summary>
        public void PlayAscendingVibration()
        {
            StartCoroutine(AscendingVibrationCoroutine());
        }

        /// <summary>
        /// Play descending vibration pattern
        /// </summary>
        public void PlayDescendingVibration()
        {
            StartCoroutine(DescendingVibrationCoroutine());
        }

        /// <summary>
        /// Stop rumble after specified delay
        /// </summary>
        public void StopRumbleAfterDelay(float delay)
        {
            StartCoroutine(StopRumbleCoroutine(delay));
        }

        #region Skill Ability Patterns

        /// <summary>
        /// Active skill vibration - medium pulse with follow-up tap
        /// </summary>
        public void PlayActiveSkillVibration()
        {
            StartCoroutine(ActiveSkillCoroutine());
        }

        /// <summary>
        /// AOE skill vibration - radial expansion effect
        /// </summary>
        public void PlayAoeSkillVibration()
        {
            StartCoroutine(AoeSkillCoroutine());
        }

        /// <summary>
        /// Ultimate skill vibration - charging sequence to peak
        /// </summary>
        public void PlayUltimateSkillVibration()
        {
            StartCoroutine(UltimateSkillCoroutine());
        }

        /// <summary>
        /// Warrior skill vibration - deep, powerful rumble
        /// </summary>
        public void PlayWarriorSkillVibration()
        {
            StartCoroutine(WarriorSkillCoroutine());
        }

        /// <summary>
        /// Mage skill vibration - crisp, high-frequency pulses
        /// </summary>
        public void PlayMageSkillVibration()
        {
            StartCoroutine(MageSkillCoroutine());
        }

        /// <summary>
        /// Monk skill vibration - rhythmic rapid pulses
        /// </summary>
        public void PlayMonkSkillVibration()
        {
            StartCoroutine(MonkSkillCoroutine());
        }

        /// <summary>
        /// Archer skill vibration - precise, calibrated pulses
        /// </summary>
        public void PlayArcherSkillVibration()
        {
            StartCoroutine(ArcherSkillCoroutine());
        }

        /// <summary>
        /// Cooldown ready vibration - double pulse
        /// </summary>
        public void PlayCooldownReadyVibration()
        {
            StartCoroutine(CooldownReadyCoroutine());
        }

        /// <summary>
        /// Cooldown active vibration - fading pulse
        /// </summary>
        public void PlayCooldownActiveVibration()
        {
            StartCoroutine(CooldownActiveCoroutine());
        }

        /// <summary>
        /// Buff applied vibration - ascending intensity
        /// </summary>
        public void PlayBuffAppliedVibration()
        {
            StartCoroutine(BuffAppliedCoroutine());
        }

        /// <summary>
        /// Debuff applied vibration - descending intensity
        /// </summary>
        public void PlayDebuffAppliedVibration()
        {
            StartCoroutine(DebuffAppliedCoroutine());
        }

        /// <summary>
        /// Shield ability vibration - defensive pulse
        /// </summary>
        public void PlayShieldAbilityVibration()
        {
            StartCoroutine(ShieldAbilityCoroutine());
        }

        /// <summary>
        /// Healing ability vibration - gentle ascending pulses
        /// </summary>
        public void PlayHealingAbilityVibration()
        {
            StartCoroutine(HealingAbilityCoroutine());
        }

        /// <summary>
        /// Crowd control vibration - inhibiting pulse sequence
        /// </summary>
        public void PlayCrowdControlVibration()
        {
            StartCoroutine(CrowdControlCoroutine());
        }

        /// <summary>
        /// Blast explosion vibration - large impact with shockwave
        /// </summary>
        public void PlayBlastExplosionVibration()
        {
            StartCoroutine(BlastExplosionCoroutine());
        }

        /// <summary>
        /// Mana insufficient vibration - three rapid taps
        /// </summary>
        public void PlayManaInsufficientVibration()
        {
            StartCoroutine(ManaInsufficientCoroutine());
        }

        #endregion

        private System.Collections.IEnumerator DelayedRumbleCoroutine(float delay, float lowFreq, float highFreq, float duration)
        {
            yield return new WaitForSeconds(delay);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(lowFreq, highFreq);
            }
            yield return new WaitForSeconds(duration);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator RapidVibrationCoroutine(float totalDuration)
        {
            float elapsed = 0f;
            while (elapsed < totalDuration && Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.7f, 0.5f);
                yield return new WaitForSeconds(0.05f);
                Gamepad.current.SetMotorSpeeds(0f, 0f);
                yield return new WaitForSeconds(0.05f);
                elapsed += 0.1f;
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator AscendingVibrationCoroutine()
        {
            // Ascending pattern: gradually increase intensity
            float[] intensities = { 0.3f, 0.5f, 0.7f, 0.9f, 1.0f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.8f, intensity * 0.6f);
                }
                yield return new WaitForSeconds(0.1f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator DescendingVibrationCoroutine()
        {
            // Descending pattern: gradually decrease intensity
            float[] intensities = { 1.0f, 0.8f, 0.6f, 0.4f, 0.2f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.8f, intensity * 0.6f);
                }
                yield return new WaitForSeconds(0.1f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator StopRumbleCoroutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        #region Skill Ability Pattern Coroutines

        private System.Collections.IEnumerator ActiveSkillCoroutine()
        {
            // Active skill: medium pulse with follow-up tap
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.7f, 0.5f);
            }
            yield return new WaitForSeconds(0.2f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
            yield return new WaitForSeconds(0.1f);
            // Follow-up tap
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.5f, 0.3f);
            }
            yield return new WaitForSeconds(0.1f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator AoeSkillCoroutine()
        {
            // AOE skill: radial expansion - start center, expand outward
            float[] lowFreqs = { 0.4f, 0.6f, 0.8f, 1.0f, 0.7f };
            float[] highFreqs = { 0.3f, 0.5f, 0.7f, 0.9f, 0.5f };

            for (int i = 0; i < lowFreqs.Length; i++)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(lowFreqs[i], highFreqs[i]);
                }
                yield return new WaitForSeconds(0.12f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator UltimateSkillCoroutine()
        {
            // Ultimate skill: charging sequence building to peak
            float[] intensities = { 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0.9f, 1.0f, 1.0f, 0.8f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.9f, intensity * 0.7f);
                }
                yield return new WaitForSeconds(0.08f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator WarriorSkillCoroutine()
        {
            // Warrior: deep, powerful rumble - emphasis on low frequency
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(1.0f, 0.4f);
            }
            yield return new WaitForSeconds(0.3f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator MageSkillCoroutine()
        {
            // Mage: crisp, high-frequency pulses - emphasis on high frequency
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.3f, 0.9f);
            }
            yield return new WaitForSeconds(0.15f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
            yield return new WaitForSeconds(0.1f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.2f, 0.8f);
            }
            yield return new WaitForSeconds(0.15f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator MonkSkillCoroutine()
        {
            // Monk: rhythmic rapid pulses - balanced high speed
            for (int i = 0; i < 4; i++)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0.6f, 0.7f);
                }
                yield return new WaitForSeconds(0.08f);
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0f, 0f);
                }
                yield return new WaitForSeconds(0.08f);
            }
        }

        private System.Collections.IEnumerator ArcherSkillCoroutine()
        {
            // Archer: precise, calibrated pulses - single precise tap
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.5f, 0.8f);
            }
            yield return new WaitForSeconds(0.1f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator CooldownReadyCoroutine()
        {
            // Cooldown ready: double pulse indicating availability
            for (int i = 0; i < 2; i++)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0.6f, 0.4f);
                }
                yield return new WaitForSeconds(0.12f);
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0f, 0f);
                }
                if (i == 0) yield return new WaitForSeconds(0.1f);
            }
        }

        private System.Collections.IEnumerator CooldownActiveCoroutine()
        {
            // Cooldown active: fading pulse indicating cooldown
            float[] intensities = { 0.7f, 0.5f, 0.3f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.6f, intensity * 0.4f);
                }
                yield return new WaitForSeconds(0.15f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator BuffAppliedCoroutine()
        {
            // Buff applied: ascending intensity indicating positive effect
            float[] intensities = { 0.4f, 0.6f, 0.8f, 1.0f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.7f, intensity * 0.5f);
                }
                yield return new WaitForSeconds(0.1f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator DebuffAppliedCoroutine()
        {
            // Debuff applied: descending intensity indicating negative effect
            float[] intensities = { 1.0f, 0.7f, 0.4f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.7f, intensity * 0.5f);
                }
                yield return new WaitForSeconds(0.1f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator ShieldAbilityCoroutine()
        {
            // Shield: defensive pulse - strong and grounding
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.9f, 0.3f);
            }
            yield return new WaitForSeconds(0.25f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator HealingAbilityCoroutine()
        {
            // Healing: gentle ascending pulses indicating restoration
            float[] intensities = { 0.3f, 0.5f, 0.7f };
            foreach (float intensity in intensities)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(intensity * 0.5f, intensity * 0.7f);
                }
                yield return new WaitForSeconds(0.15f);
            }
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator CrowdControlCoroutine()
        {
            // Crowd control: inhibiting pulse sequence
            for (int i = 0; i < 3; i++)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0.8f, 0.2f);
                }
                yield return new WaitForSeconds(0.1f);
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0f, 0f);
                }
                yield return new WaitForSeconds(0.1f);
            }
        }

        private System.Collections.IEnumerator BlastExplosionCoroutine()
        {
            // Blast explosion: large impact with shockwave sensation
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(1.0f, 0.8f);
            }
            yield return new WaitForSeconds(0.15f);
            // Shockwave effect: decreasing intensity
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0.6f, 0.4f);
            }
            yield return new WaitForSeconds(0.15f);
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }

        private System.Collections.IEnumerator ManaInsufficientCoroutine()
        {
            // Mana insufficient: three rapid taps indicating inability to act
            for (int i = 0; i < 3; i++)
            {
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0.5f, 0.5f);
                }
                yield return new WaitForSeconds(0.08f);
                if (Gamepad.current != null)
                {
                    Gamepad.current.SetMotorSpeeds(0f, 0f);
                }
                yield return new WaitForSeconds(0.08f);
            }
        }

        #endregion
    }
}
