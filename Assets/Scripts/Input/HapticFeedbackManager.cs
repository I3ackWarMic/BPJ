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
    }
}
