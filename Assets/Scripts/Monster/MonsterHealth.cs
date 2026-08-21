using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MonsterHealth : NetworkBehaviour
{
    public string monsterName = "Monster";
    public bool isBoss;
    public float maxHP = 500f;
    public NetworkVariable<float> currentHP = new NetworkVariable<float>(500f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public Slider hpSlider;

    public override void OnNetworkSpawn()
    {
        if (IsServer) currentHP.Value = maxHP;
        currentHP.OnValueChanged += OnHealthChanged;
        UpdateHPUI(currentHP.Value);
    }

    public override void OnNetworkDespawn()
    {
        currentHP.OnValueChanged -= OnHealthChanged;
    }

    public void TakeDamage(float damageAmount)
    {
        if (!IsServer || damageAmount <= 0f || currentHP.Value <= 0f) return;
        currentHP.Value = Mathf.Max(0f, currentHP.Value - damageAmount);
        if (currentHP.Value <= 0f) HandleMonsterDeathServer();
    }

    private void OnHealthChanged(float previousValue, float newValue) => UpdateHPUI(newValue);

    private void UpdateHPUI(float healthValue)
    {
        if (hpSlider == null) return;
        hpSlider.maxValue = maxHP;
        hpSlider.value = healthValue;
    }

    private void HandleMonsterDeathServer()
    {
        MultiplayerStageManager stageManager = FindFirstObjectByType<MultiplayerStageManager>();
        if (stageManager != null)
        {
            if (isBoss) stageManager.OnBossDefeatedServer();
            else stageManager.OnMonsterKilledServer();
        }
        NetworkObject networkObject = GetComponent<NetworkObject>();
        if (networkObject != null && networkObject.IsSpawned) networkObject.Despawn();
    }
}
