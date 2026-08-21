using UnityEngine;

namespace IteraQuest
{
    public class HeroLocomotion : MonoBehaviour
    {
        public Animator Animator;
        public CharacterController Controller;
        public float WalkThreshold = 0.15f;

        private void LateUpdate()
        {
            if (Animator == null) return;
            float speed = 0f;
            if (Controller != null)
                speed = new Vector3(Controller.velocity.x, 0f, Controller.velocity.z).magnitude;
            if (Animator.runtimeAnimatorController != null)
                Animator.SetFloat("Speed", speed);
        }
    }
}
