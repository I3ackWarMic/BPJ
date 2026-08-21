using Unity.Netcode;
using UnityEngine;

public class MultiplayerStageManager : NetworkBehaviour
{
    [Header("Stage Settings")]
    // ใช้ NetworkVariable เพื่อซิงค์ข้อมูลด่านและจำนวนมอนสเตอร์ให้ตรงกันทุกคนในห้องอัตโนมัติ
    public NetworkVariable<int> currentStage = new NetworkVariable<int>(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> monstersKilled = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public int monstersRequiredForBoss = 10; // กำหนดฆ่า 10 ตัวตามไอเดียหลัก

    [Header("State Flags")]
    public NetworkVariable<bool> isBossStage = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> isAutoAdvance = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // ฟังก์ชันนี้จะทำงานที่เครื่อง Host เท่านั้น เมื่อมอนสเตอร์ในฉาก 3D ถูกฆ่าตาย
    public void OnMonsterKilledServer()
    {
        if (!IsServer) return; // ป้องกันไม่ให้ Client แก้ไขข้อมูลด่านเองได้
        if (isBossStage.Value) return;

        monstersKilled.Value++;
        Debug.Log($"🖥️ [Host Server] มอนสเตอร์ทั่วไปตายแล้วสะสม: {monstersKilled.Value}/{monstersRequiredForBoss}");

        if (monstersKilled.Value >= monstersRequiredForBoss)
        {
            StartBossFightServer();
        }
    }

    private void StartBossFightServer()
    {
        if (!IsServer) return;
        isBossStage.Value = true;
        monstersKilled.Value = 0;
        
        Debug.Log($"👹 [Host Server] เริ่มคัตซีนเข้าสู้ BOSS ด่านที่ {currentStage.Value}");
        // ส่งสัญญาณบอกเครื่องผู้เล่นทุกคน (ClientRpc) ให้แสดงกราฟิกบอสเกิด
        TriggerBossSpawnClientRpc(currentStage.Value);
    }

    [ClientRpc]
    private void TriggerBossSpawnClientRpc(int stageNum)
    {
        // [จุดดีไซเนอร์แนะนำ]: ใส่โค้ดเสกโมเดลบอส 3D หรือเล่นอนิเมชันเปิดตัว เช่น โกเลมลาวาผุดขึ้นมาตรงนี้
        Debug.Log($"🎮 [Client Sync] เล่นคัตซีนบอสประจำด่าน {stageNum} บนหน้าจอของผู้เล่นทุกคน!");
    }

    // ฟังก์ชันทำงานเมื่อผู้เล่นแพ้บอส (ระบบป้องกันลูปตายซ้ำซากตามข้อ 4-5)
    public void OnPartyDefeatedServer()
    {
        if (!IsServer) return;
        Debug.Log("💥 [Host Server] ปาร์ตี้พ่ายแพ้บอส! ดำเนินการย้อนกลับด่านปลอดภัย");

        isBossStage.Value = false;
        monstersKilled.Value = 0;
        isAutoAdvance.Value = false; // ปิดปุ่มลุยอัตโนมัติทันทีเพื่อให้ผู้เล่นปลอดภัยไปซ่อมของก่อน

        if (currentStage.Value > 1)
        {
            currentStage.Value--; // เตะผู้เล่นย้อนกลับไปด่านฟาร์มก่อนหน้า
        }
    }

    // ฟังก์ชันทำงานเมื่อผู้เล่นในปาร์ตี้ช่วยกันชนะบอสสำเร็จ
    public void OnBossDefeatedServer()
    {
        if (!IsServer) return;
        Debug.Log($"🎉 [Host Server] ชนะบอส! ปลดล็อคระดับและสเกลของดร็อป");
        
        isBossStage.Value = false;
        currentStage.Value++;

        // เงื่อนไขข้อ 6-8: ผ่านครบ 10 ด่านจะวนกลับมาด่าน 1 ใหม่ในระดับความยากถัดไป (New Game+)
        if (currentStage.Value > 10)
        {
            currentStage.Value = 1;
            Debug.Log("🔥 [New Game+] ขึ้นระดับความยากถัดไป มอนสเตอร์โหดขึ้น ของดร็อปดีขึ้น!");
        }
    }
}
