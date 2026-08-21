using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class _3DCombatNetworkPlayer : NetworkBehaviour
{
    public _3DWeaponSystem weaponSystem;
    public float attackCooldown = 0.5f;
    public float moveSpeed = 5f;
    private float lastAttackTime;
    private Rigidbody rb3D;

    private void Awake() => rb3D = GetComponent<Rigidbody>();

    private void Update()
    {
        if (!IsOwner) return;

        Vector2 stickInput = Gamepad.current != null ? Gamepad.current.leftStick.ReadValue() : Vector2.zero;
        Vector3 moveDirection = new Vector3(stickInput.x, 0f, stickInput.y);
        MoveCharacter3D(Vector3.ClampMagnitude(moveDirection, 1f), moveSpeed);

        if (weaponSystem == null) return;
        bool attackPressed = Input.GetButtonDown("Fire1") ||
            (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
        if (attackPressed && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            ExecuteStrikeOnServerRpc(transform.position, transform.forward);
        }
    }

    [ServerRpc]
    private void ExecuteStrikeOnServerRpc(Vector3 position, Vector3 direction)
    {
        float damage = weaponSystem != null ? weaponSystem.CalculateCurrentDamage() : 0f;
        if (!IsServer || damage <= 0f) return;
        if (Physics.Raycast(position, direction, out RaycastHit hit, 3.5f) && (hit.collider.CompareTag("Monster") || hit.collider.CompareTag("Boss")))
        {
            MonsterHealth monster = hit.collider.GetComponentInParent<MonsterHealth>();
            if (monster != null) monster.TakeDamage(damage);
        }
        SyncAttackEffectsClientRpc();
    }

    [ClientRpc]
    private void SyncAttackEffectsClientRpc()
    {
        if (!IsOwner) Debug.Log("Remote attack effect.");
    }

    public void MoveCharacter3D(Vector3 moveDirection, float speed)
    {
        if (IsOwner) rb3D.velocity = new Vector3(moveDirection.x * speed, rb3D.velocity.y, moveDirection.z * speed);
    }
}
