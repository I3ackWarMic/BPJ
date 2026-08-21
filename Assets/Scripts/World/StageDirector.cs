using System.Collections.Generic;
using UnityEngine;

namespace IteraQuest
{
    public class StageDirector : MonoBehaviour
    {
        private static readonly List<MonsterActor> Alive = new List<MonsterActor>();
        public Transform Ground;
        public Light Sun;
        private float _spawnTimer;

        private void Update()
        {
            GameSession session = GameSession.Instance;
            if (session == null || session.State != PlayState.Farming) return;
            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f) return;
            _spawnTimer = 1.15f;
            if (Alive.Count >= 8) return;
            SpawnMonster(false);
        }

        public void StartFarming()
        {
            ClearCombatants();
            _spawnTimer = 0.2f;
            for (int i = 0; i < 4; i++) SpawnMonster(false);
        }

        public void SpawnBoss()
        {
            ClearCombatants();
            SpawnMonster(true);
        }

        public void ApplyStageVisuals()
        {
            GameSession session = GameSession.Instance;
            if (Ground != null)
                Ground.GetComponent<Renderer>().material.color = session.GroundColor;
            if (Sun != null)
                Sun.color = session.Stage == 9 ? new Color(1f, 0.55f, 0.25f) : Color.white;
        }

        public void ClearCombatants()
        {
            for (int i = Alive.Count - 1; i >= 0; i--)
            {
                if (Alive[i] != null) Destroy(Alive[i].gameObject);
            }
            Alive.Clear();
        }

        public static IEnumerable<MonsterActor> AllMonsters() => Alive;

        public static void Unregister(MonsterActor actor) => Alive.Remove(actor);

        public static MonsterActor FindNearestEnemy(Vector3 from, float range)
        {
            MonsterActor best = null;
            float bestDist = range;
            foreach (MonsterActor monster in Alive)
            {
                if (monster == null) continue;
                float dist = Vector3.Distance(from, monster.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = monster;
                }
            }
            return best;
        }

        private void SpawnMonster(bool boss)
        {
            GameSession session = GameSession.Instance;
            Vector3 pos = Random.onUnitSphere;
            pos.y = 0f;
            pos = pos.normalized * (boss ? 10f : Random.Range(6f, 16f));
            pos.y = 0.9f;
            PrimitiveType shape = boss ? PrimitiveType.Cube : PrimitiveType.Capsule;
            GameObject go = GameObject.CreatePrimitive(shape);
            go.name = boss ? session.BossName : "Monster";
            go.transform.position = pos;
            MonsterActor actor = go.AddComponent<MonsterActor>();
            actor.Body = go.GetComponent<Renderer>();
            actor.Init(boss, session.Stage, session.DifficultyMultiplier);
            Alive.Add(actor);
        }
    }
}
