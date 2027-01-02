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

        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            LogPickUpTarget();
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

    private void LogPickUpTarget()
    {
        Vector2Int facingDirection = GetFacingDirection();
        if (!_playerHand.TryFindPickUpTarget(facingDirection, out Carriable target))
        {
            Debug.Log($"PlayerHandTester: 호스트[{IsServer}] 플레이어({OwnerClientId}, 좌표{GridManager.Instance.WorldToCell(transform.position)})가 들 수 있는 대상이 없음 / 방향 [{facingDirection}]");
            return;
        }
        Debug.Log($"PlayerHandTester: 호스트[{IsServer}] 플레이어({OwnerClientId}, 좌표{GridManager.Instance.WorldToCell(transform.position)})가 들려는 물체 [{target.name}] / 위치 [{GridManager.Instance.WorldToCell(target.transform.position)}] / 방향 [{facingDirection}]");

    }

    // 임시: 캐릭터의 회전값에서 상하좌우 방향을 구함
    private Vector2Int GetFacingDirection()
    {
        Vector3 forward = transform.forward;

        // 좌우로 더 많이 향하면 왼쪽 또는 오른쪽
        if (Mathf.Abs(forward.x) > Mathf.Abs(forward.z))
        {
            return forward.x > 0 ? Vector2Int.right : Vector2Int.left;
        }

        // 아니면 위 또는 아래. 칸 번호의 y는 월드 z
        return forward.z > 0 ? Vector2Int.up : Vector2Int.down;
    }
}
