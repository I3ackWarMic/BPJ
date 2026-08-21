using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI; // สำหรับเชื่อมต่อแถบเลือด UI บนหัวมอนสเตอร์

public class MonsterHealth : NetworkBehaviour
{
    [Header("Monster Identity")]
    public string monsterName = "กัปปะป่าเวทมนตร์";
    public bool isBoss = false; // ติ๊กถูกใน Inspector หากวัตถุนี้คือบอสประจำด่าน

    [Header("Health Settings")]
    public float maxHP = 500f;
    // ใช้ NetworkVariable เพื่อให้ทุกคนในห้องเห็นแถบเลือดมอนสเตอร์ลดลงพร้อมกันแบบเรียลไทม์
    public NetworkVariable<float> currentHP = new NetworkVariable<float>(500f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [Header("UI Canvas Connection (Optional)")]
    public Slider hpSlider; // ลากหลอด UI Slider ที่ลอยอยู่บนหัวมอนสเตอร์มาใส่ช่องนี้ (ถ้ามี)

    public override void OnNetworkSpawn()
    {
        // เมื่อมอนสเตอร์เกิดมา ให้ Host ตั้งค่าเลือดให้เต็มหลอดเริ่มต้น
        if (IsServer)
        {
            currentHP.Value = maxHP;
        }

        // ลงทะเบียนรับฟังคำสั่งเมื่อค่าเลือดมีการเปลี่ยนแปลง เพื่ออัปเดตหน้าจอ UI
        currentHP.OnValueChanged += OnHealthChanged;
        UpdateHPUI(currentHP.Value);
    }

    public override void OnNetworkDespawn()
    {
        currentHP.OnValueChanged -= OnHealthChanged;
    }

    // ฟังก์ชันรับดาเมจ (จะถูกเรียกใช้จากเครื่อง Host เท่านั้น ผ่านสคริปต์ฟันดาบเดิม)
    public void TakeDamage(float damageAmount)
    {
        if (!IsServer) return; // ป้องกันไม่ให้เครื่อง Client แอบแก้ไขค่าเลือดเอง
        if (currentHP.Value <= 0) return;

        currentHP.Value -= damageAmount;
        Debug.Log($"🖥️ [Host Server] {monsterName} โดนโจมตี! เลือดเหลือ: {currentHP.Value}/{maxHP}");

        if (currentHP.Value <= 0)
        {
            currentHP.Value = 0;
            HandleMonsterDeathServer();
        }
    }

    // ทำงานเมื่อเลือดเปลี่ยนค่า เพื่อซิงค์หลอดเลือดให้ผู้เล่นทุกคนเห็นตรงกัน (UX/UI)
    private void OnHealthChanged(float previousValue, float newValue)
    {
        UpdateHPUI(newValue);
    }

    private void UpdateHPUI(float healthValue)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = healthValue;
        }
    }

    // ฟังก์ชันจัดการตอนมอนสเตอร์ตาย รันเฉพาะที่เครื่อง Host
    private void HandleMonsterDeathServer()
    {
        if (!IsServer) return;
        Debug.Log($"💀 [Host Server] {monsterName} ตายแล้ว!");

        // 1. ค้นหาระบบจัดการด่านเพื่อส่งแต้มไปสะสม (ตามเงื่อนไขด่านฟาร์ม 10 ตัว)
        MultiplayerStageManager stageManager = FindFirstObjectByType<MultiplayerStageManager>();
        if (stageManager != null)
        {
            if (isBoss)
            {
                stageManager.OnBossDefeatedServer(); // ชนะบอส -> เลื่อนด่านถัดไป (ข้อ 5)
            }
            else
            {
                stageManager.OnMonsterKilledServer(); // ชนะมอนทั่วไป -> สะสมแต้มครบ 10 ตัว (ข้อ 4)
            }
        }

        // 2. ลอจิกการสุ่มจ่ายรางวัลดรอปไอเทมตามเกรดสี (ไอเดียข้อ 6-8)
        CalculateDropRewardsServer();

        // 3. ส่งคำสั่งแจ้งเครื่องทุกคนให้เล่นเอฟเฟกต์มอนสเตอร์สลายร่างหายไป
        TriggerDeathEffectClientRpc();

        // 4. ทำลายวัตถุ 3D ชิ้นนี้ออกจากระบบเน็ตเวิร์ก
        NetworkObject networkObject = GetComponent<NetworkObject>();
        if (networkObject != null && networkObject.IsSpawned)
        {
            networkObject.Despawn();
        }
    }

    [ClientRpc]
    private void TriggerDeathEffectClientRpc()
    {
        // [จุดดีไซเนอร์แนะนำ]: ใส่เอฟเฟกต์เศษพิกเซลกระจาย หรือวิญญาณลอยออกจากตัวมอนสเตอร์ตรงนี้
        Debug.Log($"✨ [Client Sync] {monsterName} เล่นแอนิเมชันตายบนหน้าจอของผู้เล่นทุกคน!");
    }

    // ระบบจำลองการดรอปของตามอัตราเปอร์เซ็นต์ในเอกสารไอเดียของคุณ
    private void CalculateDropRewardsServer()
    {
        float roll = Random.Range(0f, 100f);
        Debug.Log($"🎲 [Host Server] ทอยเต๋าอัตราดรอปได้: {roll}%");

        // อ้างอิงตามเกณฑ์ไอเดียหน้า 2: ขาว 70%, เขียว 20%, ฟ้า 7%, ม่วง 2.5%, ส้ม 0.5%
        if (roll <= 0.5f)
        {
            Debug.Log("🟠 [Drop Legendary!] ยินดีด้วย บอส/มอนสเตอร์ดรอปอาวุธส้มระดับตำนาน (สเตตัสสุ่ม 3 ช่อง) แสงส้มออกจอ!");
        }
        else if (roll <= 3.0f) // 0.5 + 2.5
        {
            Debug.Log("🟣 [Drop Epic] ดรอปของม่วงมหากาพย์ มอบรูฝังพลอย 1 รู");
        }
        else if (roll <= 10.0f) // 3.0 + 7.0
        {
            Debug.Log("🔵 [Drop Rare] ดรอปของฟ้าหายยาก เริ่มมีสเตตัสเสริม 1 ช่อง");
        }
        else if (roll <= 30.0f) // 10.0 + 20.0
        {
            Debug.Log("🟢 [Drop Uncommon] ดรอปของเขียวระดับดี เหมาะสำหรับช่วงต้นเกม");
        }
        else
        {
            Debug.Log("⚪ [Drop Common] ดรอปขยะทั่วไปสีขาว (ระบบเตรียมส่งเข้าฟังก์ชันย่อยออโต้เพื่อเปลี่ยนเป็นผงตีบวกต่อไป)");
        }
    }
}
