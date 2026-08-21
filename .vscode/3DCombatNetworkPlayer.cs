using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class _3DCombatNetworkPlayer : NetworkBehaviour
{
    [Header("Dependencies")]
    public _3DWeaponSystem weaponSystem; 
    
    [Header("Combat Stats")]
    public float attackCooldown = 0.5f;
    public float moveSpeed = 5f;
    private float lastAttackTime;
    
    private Rigidbody rb3D;

    void Start()
    {
        rb3D = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!IsOwner) return;

        Vector2 stickInput = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue() : Vector2.zero;
        Vector3 moveDirection = new Vector3(stickInput.x, 0f, stickInput.y);
        MoveCharacter3D(Vector3.ClampMagnitude(moveDirection, 1f), moveSpeed);

        bool attackPressed = Input.GetButtonDown("Fire1") ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        if (attackPressed && Time.time >= lastAttackTime + attackCooldown)
        {
            if (weaponSystem == null)
            {
                Debug.LogWarning("Weapon system is not assigned.");
                return;
            }

            lastAttackTime = Time.time;

            PlayAttackAnimationLocal();

            ExecuteStrikeOnServerRpc(transform.position, transform.forward);
        }
    }

    private void PlayAttackAnimationLocal()
    {
        Debug.Log("🗡️ [Local Animation] ตัวละครเหวี่ยงดาบโจมตีมุมมองผ่านไหล่ 3D สะใจ!");
    }

    [ServerRpc]
    private void ExecuteStrikeOnServerRpc(Vector3 position, Vector3 direction)
    {
        if (!IsServer) return;

        float damage = weaponSystem != null ? weaponSystem.CalculateCurrentDamage() : 0f;
        if (damage <= 0f) return;
        
        Debug.Log($"🖥️ [Host Server] สัญญาณโจมตีส่งถึงโฮสต์แล้ว ดาเมจฐาน: {damage}");

        RaycastHit hit;
        if (Physics.Raycast(position, direction, out hit, 3.5f))
        {
            if (hit.collider.CompareTag("Monster") || hit.collider.CompareTag("Boss"))
            {
                Debug.Log($"💥 [Host Server] ดาบโจมตีโดนตัว {hit.collider.name}! ดำเนินการหักสเตตัสเลือดแล้ว");
                
                // เอารหัสคำสั่งหักเลือดมอนสเตอร์มาใส่อยู่ตรงนี้อย่างถูกต้อง (เชื่อมกับตัวแปร hit บรรทัดบน)
                MonsterHealth monster = hit.collider.GetComponentInParent<MonsterHealth>();
                if (monster != null)
                {
                    monster.TakeDamage(damage);
                }
            }
        }

        SyncAttackEffectsClientRpc();
    }

    [ClientRpc]
    private void SyncAttackEffectsClientRpc()
    {
        if (IsOwner) return;
        Debug.Log("✨ [Client Sync] เห็นเพื่อนร่วมทีมกดคอมโบฟันดาบ แสดงเอฟเฟกต์แสงกระจายรอบทิศทาง");
    }

    public void MoveCharacter3D(Vector3 moveDirection, float speed)
    {
        if (!IsOwner) return;
        rb3D.velocity = new Vector3(moveDirection.x * speed, rb3D.velocity.y, moveDirection.z * speed);
    }
}
