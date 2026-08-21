using UnityEngine;
using UnityEngine.AI; // จำเป็นต้องใช้เพื่อคุมระบบ NavMesh AI เดินตามเส้นทางฉาก 3D

[RequireComponent(typeof(NavMeshAgent))]
public class CompanionAI : MonoBehaviour
{
    [Header("AI Follow Settings")]
    public Transform playerLeader; // ลากตัวละครหลัก (ตัวเรา) มาใส่ช่องนี้เพื่อให้บอทวิ่งตาม
    public float followRadius = 3f; // ระยะห่างที่บอทจะหยุดวิ่งตามเพื่อไม่ให้เดินเบียดทับตัวเรา

    [Header("Combat Settings")]
    public float attackRange = 2.5f;
    public float attackCooldown = 1f;
    private float nextAttackTime;

    private NavMeshAgent navAgent;
    private GameObject currentTarget;

    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (playerLeader == null) return;

        // 1. ตรวจสอบสถานะการต่อสู้: สแกนหาว่าตัวละครหลัก (ผู้เล่น) กำลังมีปัญหารุมสับเป้าหมายไหนอยู่หรือไม่
        ScanForLeaderTarget();

        if (currentTarget != null)
        {
            // โหมดต่อสู้: สั่งให้บอทวิ่งพุ่งเข้าไปหามอนสเตอร์เป้าหมายตัวนั้นทันที
            navAgent.SetDestination(currentTarget.transform.position);

            float distanceToTarget = Vector3.Distance(transform.position, currentTarget.transform.position);
            if (distanceToTarget <= attackRange && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                BotAttack();
            }
        }
        else
        {
            // โหมดเดินตามปกติ: สั่งให้บอทวิ่งตามหลังผู้เล่นในระยะความห่างที่ปลอดภัยไม่เกะกะสายตากล้องผ่านไหล่
            float distanceToLeader = Vector3.Distance(transform.position, playerLeader.position);
            if (distanceToLeader > followRadius)
            {
                navAgent.SetDestination(playerLeader.position);
            }
        }
    }

    // ระบบตรวจหาเป้าหมายอัจฉริยะเพื่อให้บอทช่วยรุมตีมอนสเตอร์ (Companion AI Logic)
    private void ScanForLeaderTarget()
    {
        // จำลองการดักจับลอจิก: สแกนหาวัตถุรอบตัวผู้เล่นหลักระยะ 10 เมตรว่ามีมอนสเตอร์หลงเหลืออยู่ไหม
        Collider[] hitColliders = Physics.OverlapSphere(playerLeader.position, 10f);
        foreach (var hitCollider in hitColliders)
        {
            // ตรวจสอบเงื่อนไข Tag ของมอนสเตอร์ตามสถาปัตยกรรม P2P ที่วิศวกรเน็ตเวิร์กตั้งเกณฑ์ไว้
            if (hitCollider.CompareTag("Monster") || hitCollider.CompareTag("Boss"))
            {
                currentTarget = hitCollider.gameObject;
                return; // พบเป้าหมายให้ช่วยผู้เล่นรุมโจมตีทันที
            }
        }
        currentTarget = null; // ไม่มีศัตรูในระยะ ให้สลับกลับสู่โหมดวิ่งตามผู้เล่นปกติ
    }

    private void BotAttack()
    {
        if (currentTarget == null) return;
        
        // คำนวณหักเลือดมอนสเตอร์ข้ามระบบเน็ตเวิร์ก
        MonsterHealth enemyHealth = currentTarget.GetComponent<MonsterHealth>();
        if (enemyHealth != null)
        {
            float botDamage = 30f; // พลังโจมตีพื้นฐานของผู้ช่วยบอท
            enemyHealth.TakeDamage(botDamage);
            Debug.Log($"⚔️ [Companion AI] ผู้ช่วยบอทวิ่งเข้าสับโจมตีรุมเร้าใส่ {currentTarget.name} ดาเมจ: {botDamage}");
        }
    }
}
