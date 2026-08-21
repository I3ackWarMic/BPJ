using Unity.Netcode;
using UnityEngine;

public class MultiplayerStageManager : NetworkBehaviour
{
    public NetworkVariable<int> currentStage = new NetworkVariable<int>(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> monstersKilled = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> isBossStage = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> isAutoAdvance = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public int monstersRequiredForBoss = 10;

    public void OnMonsterKilledServer()
    {
        if (!IsServer || isBossStage.Value) return;
        monstersKilled.Value++;
        if (monstersKilled.Value >= monstersRequiredForBoss)
        {
            isBossStage.Value = true;
            monstersKilled.Value = 0;
            TriggerBossSpawnClientRpc(currentStage.Value);
        }
    }

    [ClientRpc]
    private void TriggerBossSpawnClientRpc(int stageNum)
    {
        Debug.Log($"Boss stage {stageNum} started.");
    }

    public void OnPartyDefeatedServer()
    {
        if (!IsServer) return;
        isBossStage.Value = false;
        monstersKilled.Value = 0;
        isAutoAdvance.Value = false;
        if (currentStage.Value > 1) currentStage.Value--;
    }

    public void OnBossDefeatedServer()
    {
        if (!IsServer) return;
        isBossStage.Value = false;
        currentStage.Value = currentStage.Value >= 10 ? 1 : currentStage.Value + 1;
    }
}
