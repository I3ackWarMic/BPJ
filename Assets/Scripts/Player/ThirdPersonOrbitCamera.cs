using UnityEngine;
using UnityEngine.InputSystem;

namespace IteraQuest
{
    public class ThirdPersonOrbitCamera : MonoBehaviour
    {
        public Transform Target;
        public float Distance = 8.5f;
        public float Height = 3.2f;
        public float Sensitivity = 140f;
        public float GamepadSensitivity = 200f;
        public float MinPitch = -10f;
        public float MaxPitch = 55f;

        private float _yaw = 40f;
        private float _pitch = 18f;

        private void LateUpdate()
        {
            if (Target == null) return;

            // Mouse input
            if (Input.GetMouseButton(1) || Input.GetMouseButton(0) && Input.GetKey(KeyCode.LeftAlt))
            {
                _yaw += Input.GetAxis("Mouse X") * Sensitivity * Time.deltaTime;
                _pitch -= Input.GetAxis("Mouse Y") * Sensitivity * Time.deltaTime;
                _pitch = Mathf.Clamp(_pitch, MinPitch, MaxPitch);
            }

            // Gamepad input (right stick for camera rotation)
            if (Gamepad.current != null)
            {
                Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
                if (rightStick.sqrMagnitude > 0.01f)
                {
                    _yaw += rightStick.x * GamepadSensitivity * Time.deltaTime;
                    _pitch -= rightStick.y * GamepadSensitivity * Time.deltaTime;
                    _pitch = Mathf.Clamp(_pitch, MinPitch, MaxPitch);
                }
            }

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 offset = rotation * new Vector3(0f, 0f, -Distance) + Vector3.up * Height * 0.15f;
            transform.position = Target.position + offset;
            transform.LookAt(Target.position + Vector3.up * Height * 0.45f);
        }
    }
}
