using UnityEngine;

namespace IteraQuest
{
    public class Projectile : MonoBehaviour
    {
        private MonsterActor _target;
        private float _damage;
        private StatusEffect _effect;
        private float _life = 3f;

        public static void Fire(Vector3 from, MonsterActor target, float damage, Color color, StatusEffect effect)
        {
            if (target == null) return;
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Projectile";
            ball.transform.position = from;
            ball.transform.localScale = Vector3.one * 0.28f;
            UnityEngine.Object.Destroy(ball.GetComponent<Collider>());
            ball.GetComponent<Renderer>().material.color = color;
            Projectile projectile = ball.AddComponent<Projectile>();
            projectile._target = target;
            projectile._damage = damage;
            projectile._effect = effect;
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_target == null || _life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            transform.position = Vector3.MoveTowards(transform.position, _target.transform.position + Vector3.up, 22f * Time.deltaTime);
            if (Vector3.Distance(transform.position, _target.transform.position) < 0.7f)
            {
                _target.TakeDamage(_damage, false, transform.position);
                if (_effect != StatusEffect.None) _target.ApplyStatus(_effect, 2.5f);
                Destroy(gameObject);
            }
        }
    }

    public static class CombatVfx
    {
        public static void SpawnSlash(Vector3 position, HeroClass heroClass)
        {
            GameObject flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flash.transform.position = position + Vector3.up;
            flash.transform.localScale = Vector3.one * 0.4f;
            UnityEngine.Object.Destroy(flash.GetComponent<Collider>());
            Color color = Color.white;
            if (heroClass == HeroClass.Mage) color = new Color(0.4f, 0.6f, 1f);
            if (heroClass == HeroClass.Warrior) color = new Color(1f, 0.85f, 0.4f);
            flash.GetComponent<Renderer>().material.color = color;
            UnityEngine.Object.Destroy(flash, 0.12f);
        }

        public static void SpawnMeteor(Vector3 position)
        {
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.transform.position = position + Vector3.up * 10f;
            rock.transform.localScale = Vector3.one * 1.6f;
            UnityEngine.Object.Destroy(rock.GetComponent<Collider>());
            rock.GetComponent<Renderer>().material.color = new Color(1f, 0.25f, 0.05f);
            UnityEngine.Object.Destroy(rock, 0.6f);
        }
    }
}
