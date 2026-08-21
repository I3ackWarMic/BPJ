using UnityEngine;
using UnityEngine.InputSystem;

namespace IteraQuest
{
    /// <summary>
    /// Centralized gamepad input helper for consistent controller mapping across the game.
    /// Supports navigation, selection, camera control, and menu interactions.
    /// </summary>
    public static class GamepadInputHelper
    {
        /// <summary>
        /// Get movement input from left stick (returns Vector2 with x, y values)
        /// </summary>
        public static Vector2 GetMovementInput()
        {
            if (Gamepad.current == null) return Vector2.zero;
            return Gamepad.current.leftStick.ReadValue();
        }

        /// <summary>
        /// Get camera rotation input from right stick (returns Vector2 with x, y values)
        /// </summary>
        public static Vector2 GetCameraInput()
        {
            if (Gamepad.current == null) return Vector2.zero;
            return Gamepad.current.rightStick.ReadValue();
        }

        /// <summary>
        /// Get menu navigation input (D-Pad or left stick)
        /// </summary>
        public static Vector2 GetMenuNavigationInput()
        {
            if (Gamepad.current == null) return Vector2.zero;

            Vector2 dpadInput = Vector2.zero;
            if (Gamepad.current.dpad.up.isPressed) dpadInput.y += 1f;
            if (Gamepad.current.dpad.down.isPressed) dpadInput.y -= 1f;
            if (Gamepad.current.dpad.left.isPressed) dpadInput.x -= 1f;
            if (Gamepad.current.dpad.right.isPressed) dpadInput.x += 1f;

            if (dpadInput != Vector2.zero) return dpadInput;

            Vector2 leftStick = Gamepad.current.leftStick.ReadValue();
            if (leftStick.sqrMagnitude > 0.5f) return leftStick;

            return Vector2.zero;
        }

        /// <summary>
        /// Check if the confirm/select button (South button / X on Xbox) was pressed this frame
        /// </summary>
        public static bool IsSelectPressedThisFrame()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonSouth.wasPressedThisFrame;
        }

        /// <summary>
        /// Check if the confirm/select button is currently pressed
        /// </summary>
        public static bool IsSelectPressed()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonSouth.isPressed;
        }

        /// <summary>
        /// Check if the cancel/back button (East button / B on Xbox) was pressed this frame
        /// </summary>
        public static bool IsCancelPressedThisFrame()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonEast.wasPressedThisFrame;
        }

        /// <summary>
        /// Check if the cancel/back button is currently pressed
        /// </summary>
        public static bool IsCancelPressed()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonEast.isPressed;
        }

        /// <summary>
        /// Check if attack/action button (West button / Y on Xbox) was pressed this frame
        /// </summary>
        public static bool IsActionPressedThisFrame()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonWest.wasPressedThisFrame;
        }

        /// <summary>
        /// Check if attack/action button is currently pressed
        /// </summary>
        public static bool IsActionPressed()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonWest.isPressed;
        }

        /// <summary>
        /// Check if primary attack button (North button / Y on Xbox) was pressed this frame
        /// </summary>
        public static bool IsPrimaryAttackPressedThisFrame()
        {
            if (Gamepad.current == null) return false;
            return Gamepad.current.buttonNorth.wasPressedThisFrame;
        }

        /// <summary>
        /// Check if any gamepad is currently connected
        /// </summary>
        public static bool IsGamepadConnected()
        {
            return Gamepad.current != null;
        }

        /// <summary>
        /// Get left trigger value (LT)
        /// </summary>
        public static float GetLeftTrigger()
        {
            if (Gamepad.current == null) return 0f;
            return Gamepad.current.leftTrigger.ReadValue();
        }

        /// <summary>
        /// Get right trigger value (RT)
        /// </summary>
        public static float GetRightTrigger()
        {
            if (Gamepad.current == null) return 0f;
            return Gamepad.current.rightTrigger.ReadValue();
        }
    }
}
