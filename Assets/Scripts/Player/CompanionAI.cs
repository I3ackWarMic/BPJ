using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CompanionAI : MonoBehaviour
{
    public Transform playerLeader;
    public float followRadius = 3f;
    public float attackRange = 2.5f;
    public float attackCooldown = 1f;

    private NavMeshAgent navAgent;
    private GameObject currentTarget;
    private float nextAttackTime;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (playerLeader == null || !navAgent.isOnNavMesh) return;

        ScanForLeaderTarget();
        if (currentTarget != null)
        {
            navAgent.SetDestination(currentTarget.transform.position);
            if (Vector3.Distance(transform.position, currentTarget.transform.position) <= attackRange && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                BotAttack();
            }
        }
        else if (Vector3.Distance(transform.position, playerLeader.position) > followRadius)
        {
            navAgent.SetDestination(playerLeader.position);
        }
        else
        {
            navAgent.ResetPath();
        }
    }

    private void ScanForLeaderTarget()
    {
        currentTarget = null;
        Collider[] hitColliders = Physics.OverlapSphere(playerLeader.position, 10f);
        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Monster") || hitCollider.CompareTag("Boss"))
            {
                currentTarget = hitCollider.gameObject;
                return;
            }
        }
    }

    private void BotAttack()
    {
        MonsterHealth enemyHealth = currentTarget.GetComponentInParent<MonsterHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(30f);
        }
    }
}
