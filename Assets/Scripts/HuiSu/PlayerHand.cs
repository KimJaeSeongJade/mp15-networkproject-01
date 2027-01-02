using Unity.Netcode;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 플레이어가 들고 있는 대상의 저장 및 동기화, 들려는 대상 찾기
/// </summary>
public class PlayerHand : NetworkBehaviour
{
    // 든 대상의 번호, 선언할 때 빈손으로 시작
    private NetworkVariable<NetworkObjectReference> _heldObject =
        new NetworkVariable<NetworkObjectReference>((NetworkObject)null);

    /// <summary>
    /// 빈손인지 확인시키는 프로퍼티. 저장된 대상 번호로만 판단
    /// 대상 번호는 있지만 대상을 찾지 못한 경우는 빈손이 아님
    /// </summary>
    public bool IsEmpty => _heldObject.Value.Equals(new NetworkObjectReference((NetworkObject)null));

    /// <summary>
    /// 든 대상을 찾아 전달. 빈손이거나 대상을 찾지 못하면 false
    /// 전달은 reference가 아닌 NetworkObject타입으로 전달
    /// </summary>
    public bool TryGetHeldObject(out NetworkObject heldObject)
    {
        return _heldObject.Value.TryGet(out heldObject);
    }

    
    /// <summary>
    /// 들려는 대상을 저장하고 들었는지 성공 여부를 반환. 호스트에서만 실행
    /// </summary>
    private bool TrySetHeldObject(NetworkObject target)
    {
        if (!IsServer) return false;

        // 빈손이 아니면 false 반환 (이미 다른 것을 들고 있음)
        if(!IsEmpty) return false;
        
        if (target == null) return false;
        if (!target.IsSpawned) return false;
        
        _heldObject.Value = (NetworkObjectReference)target;
        
        return true;
    }
    
    /// <summary>
    /// 들고자 하는 대상을 찾아 target에 담아 전달
    /// 내가 현재 위치한 칸을 먼저 확인한 뒤, 없으면 정면 기준 1칸 앞을 확인
    /// 두 위치에 모두 없으면 false
    /// </summary>
    public bool TryFindPickUpTarget(Vector2Int facingDirection, out Carriable target)
    {
        if (GridManager.Instance == null)
        {
            target = null;
            return false;
        }
        
        Vector2Int cell = GetCurrentCell();
        // 현재 위치한 칸에 물체가 있는지 먼저 검사
        if (!TryFindTargetInCell(cell, out target))
        {
            Vector2Int facingCell = cell + facingDirection;
            // 현재 위치에서 찾지 못했다면 전방 1칸 앞에서 찾기
            return TryFindTargetInCell(facingCell, out target);
        }

        return true;
    }
    
    // 플레이어의 현재 위치를 좌표값으로 전환
    // 임시: 플레이어가 직접 이동한 칸은 아직 기록되지 않아 직접 계산함. 
    // 플레이어 이동 기록이 구현되면 기록된 칸을 읽도록 변경
    private Vector2Int GetCurrentCell()
    {
        Vector2Int cell = GridManager.Instance.WorldToCell(NetworkObject.transform.position);
        return cell;
    }
    
    // 한 칸에서 폭탄 > 플레이어 > 아이템 순서대로 종류를 찾아 target에 담아 전달
    private bool TryFindTargetInCell(Vector2Int cell, out Carriable target)
    {
        IReadOnlyList<GameObject> cellObjects = GridManager.Instance.GetContainedObject(cell);
        if (TryFindTargetByType(cellObjects, CarriableType.Bomb,  out target)) return true;
        if (TryFindTargetByType(cellObjects, CarriableType.Player, out target)) return true;
        if (TryFindTargetByType(cellObjects, CarriableType.Item, out target)) return true;
        return false;
    }
    
    // 한 칸에 존재하는 물체 목록에서 [들기 가능한 물체] 중 [지정한 종류의 물체]를 찾아 target에 담아 전달
    // 한 칸에 배치된 물체는 나중에 놓인 물체부터 확인(선입후출 규칙을 지키기 위해)
    private bool TryFindTargetByType(IReadOnlyList<GameObject> cellObjects, CarriableType findType, out Carriable target)
    {
        for (int i = cellObjects.Count - 1; i >= 0; i--)
        {
            GameObject cellObject = cellObjects[i];
            
            if (cellObject == null) continue;
            if (!cellObject.TryGetComponent<Carriable>(out Carriable carriable)) continue;
            if (carriable.Type != findType) continue;
            if (!IsPickable(carriable)) continue;
            
            target = carriable;
            return true;
        }
        
        target = null;
        return false;
    }

    // 들려는 물체가 들 수 있는지 판단
    private bool IsPickable(Carriable target)
    {
        // 바닥에 있는 물체만 들 수 있음
        if (target.State != CarryState.Grounded) return false;
        
        // 자기 자신은 들 대상에서 제외
        if (target.NetworkObject == NetworkObject ) return false;
        
        // ICarriable이 없거나, 물체가 들수 없다고 반환되면 제외
        // 예시: 폭탄 장갑이 없음에도 폭탄을 들려는 경우
        if (!target.TryGetComponent<ICarriable>(out ICarriable iCarriable)) return false;
        if (!iCarriable.CanBePickedUp(NetworkObject)) return false;
        
        return true;
    }
    
}
