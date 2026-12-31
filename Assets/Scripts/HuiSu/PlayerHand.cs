using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 플레이어가 들고 있는 대상의 저장 및 동기화 담당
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
    public bool IsEmpty { get { return _heldObject.Value.Equals(new NetworkObjectReference((NetworkObject)null)); } }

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
    
}