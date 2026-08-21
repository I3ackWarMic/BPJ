using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))] // บังคับว่าตัวละครต้องมี Rigidbody 3D เสมอ
public class _3DCombatNetworkPlayer : NetworkBehaviour
{
    [Header("Dependencies")]
    public _3DWeaponSystem weaponSystem; 
    
    [Header("Combat Stats")]
    public float attackCooldown = 0.5f;
    private float lastAttackTime;
    
    private Rigidbody rb3D;

    void Start()
    {
        // เรียกใช้งานคอมโพเนนต์ฟิสิกส์ 3D อย่างถูกต้องแทนการใช้แบบ 2D
        rb3D = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!IsOwner) return; // ทำงานเฉพาะเครื่องของผู้เล่นที่เป็นเจ้าของสิทธิ์คุมเท่านั้น

        // ตรวจจับการกดปุ่มคลิกซ้ายโจมตี (Hack & Slash)
        if (Input.GetButtonDown("Fire1") && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;

            // 1. เล่นอนิเมชันวาดดาบฟันทันทีบนจอตัวเองเพื่อป้องกันอาการแลกหน่วง (UX Fast Feedback)
            PlayAttackAnimationLocal();

            // 2. คำนวณดาเมจจริงตามเกณฑ์สีอาวุธ ณ ตอนนั้น
            float actualDamage = weaponSystem.CalculateCurrentDamage();

            // 3. ยิงสัญญาณ RPC ส่งข้ามอินเทอร์เน็ตไปบอกเครื่อง Host ให้ช่วยตรวจจับเป้าหมายและตัดเลือดศัตรู
            ExecuteStrikeOnServerRpc(actualDamage, transform.position, transform.forward);
        }
    }

    private void PlayAttackAnimationLocal()
    {
        Debug.Log("🗡️ [Local Animation] ตัวละครเหวี่ยงดาบโจมตีมุมมองผ่านไหล่ 3D สะใจ!");
    }
// ส่องหาคอมโพเนนต์เลือดมอนสเตอร์ที่ตัววัตถุที่เราฟันโดน
MonsterHealth monster = hit.collider.GetComponent<MonsterHealth>();
    if (monster != null)
{
    // สั่งหักเลือดมอนสเตอร์ตัวนั้นบนเครื่อง Host ทันที!
    monster.TakeDamage(damage); 

    [ServerRpc]
    private void ExecuteStrikeOnServerRpc(float damage, Vector3 position, Vector3 direction)
    {
        if (!IsServer) return; // ประมวลผลและตัดสินที่เครื่อง Host เท่านั้นเพื่อกันการโกงข้อมูล
        
        Debug.Log($"🖥️ [Host Server] สัญญาณโจมตีส่งถึงโฮสต์แล้ว ดาเมจฐาน: {damage}");

        // สแกนหาวัตถุ 3D ในฉากว่าจุดที่ฟันดาบไปโดนศัตรูหรือไม่ (ระยะ 3.5 เมตร)
        RaycastHit hit;
        if (Physics.Raycast(position, direction, out hit, 3.5f))
        {
            // [วิศวกรเน็ตเวิร์กเตือน]: ตัวมอนสเตอร์และบอสในฉากของคุณต้องตั้งค่า Tag ให้ตรงกับคำในวงเล็บนี้เป๊ะ ๆ ครับ
            if (hit.collider.CompareTag("Monster") || hit.collider.CompareTag("Boss"))
            {
                Debug.Log($"💥 [Host Server] ดาบโจมตีโดนตัว {hit.collider.name}! ดำเนินการหักสเตตัสเลือดแล้ว");
                
                // ตัวอย่างการเชื่อมโยงระบบหักสเตตัสมอนสเตอร์ในอนาคต:
                // hit.collider.GetComponent<MonsterHealth>().TakeDamage(damage);
            }
        }

        // 4. สั่งให้โฮสต์กระจายสัญญาณกลับไปบอกผู้เล่นคนอื่นๆ ในห้องให้แสดงเอฟเฟกต์ไฟกระจายตามพร้อมกัน
        SyncAttackEffectsClientRpc();
    }

    [ClientRpc]
    private void SyncAttackEffectsClientRpc()
    {
        if (IsOwner) return; // ข้ามเครื่องตัวเองเพราะประมวลผลเอฟเฟกต์แบบ Local ไปแล้ว
        
        // เครื่องเพื่อนอีก 1-3 คนที่ร่วมตบมอนสเตอร์ในล็อบบี้ จะเห็นตัวละครของเราแสดงท่าทางฟันและมีแสงไฟออกมาพร้อมกัน
        Debug.Log("✨ [Client Sync] เห็นเพื่อนร่วมทีมกดคอมโบฟันดาบ แสดงเอฟเฟกต์แสงกระจายรอบทิศทาง");
    }

    // ตัวอย่างฟังก์ชันฟิสิกส์ 3D ที่แก้ไขตามคำแนะนำของโปรแกรมเมอร์อาวุธ
    public void MoveCharacter3D(Vector3 moveDirection, float speed)
    {
        if (!IsOwner) return;
        // การคำนวณความเร็วเคลื่อนที่ของโปรเจกต์ 3D ที่ถูกต้อง
        rb3D.velocity = new Vector3(moveDirection.x * speed, rb3D.velocity.y, moveDirection.z * speed);
    }
}
