using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHandTester : NetworkBehaviour
{
    private PlayerHand _playerHand;

    private void Awake()
    {
        _playerHand = GetComponent<PlayerHand>();
    }

    private void Update()
    {
        ReadInput();
    }

    private void ReadInput()
    {
        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            LogState();
        }

        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            HoldTestItem();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            DespawnTestItem();
        }
    }

    private void LogState()
    {
        _playerHand.TryGetHeldObject(out NetworkObject heldObject);
        Debug.Log($"PlayerHandTester: {OwnerClientId}의 빈손 여부: {_playerHand.IsEmpty} / 든 대상: {heldObject}");
    }

    private void HoldTestItem()
    {
        if (!IsServer || !IsOwner) return;
        GameObject obj = GameObject.Find("TestItem");
        if (obj == null) return;
        NetworkObject netObj = obj.GetComponent<NetworkObject>();
        _playerHand.SendMessage("TrySetHeldObject", netObj);
    }

    private void DespawnTestItem()
    {
        if (!IsServer || !IsOwner) return;
        if (!_playerHand.TryGetHeldObject(out NetworkObject heldObject)) return;
        heldObject.Despawn();
    }
}
