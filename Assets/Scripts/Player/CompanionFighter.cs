using UnityEngine;

namespace IteraQuest
{
    public class CompanionFighter : MonoBehaviour
    {
        public float Damage = 18f;
        public float Range = 2.4f;
        private float _timer;
        private Transform _leader;

        public void Bind(Transform leader, Color color)
        {
            _leader = leader;
            GetComponent<Renderer>().material.color = color;
        }

        private void Update()
        {
            if (_leader == null) return;
            Vector3 follow = _leader.position - transform.forward * 0.1f + transform.right * (transform.GetInstanceID() % 2 == 0 ? 1.6f : -1.6f);
            follow.y = transform.position.y;
            transform.position = Vector3.MoveTowards(transform.position, follow, 6f * Time.deltaTime);
            MonsterActor target = StageDirector.FindNearestEnemy(transform.position, 12f);
            if (target == null) return;
            transform.LookAt(new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z));
            if (Vector3.Distance(transform.position, target.transform.position) > Range)
            {
                transform.position = Vector3.MoveTowards(transform.position, target.transform.position, 5f * Time.deltaTime);
                return;
            }
            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = 0.9f;
            target.TakeDamage(Damage, false, transform.position);
        }
    }
}
