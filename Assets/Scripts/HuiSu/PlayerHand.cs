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
    /// 빈손인지 확인. 저장된 대상 번호로만 판단
    /// 대상 번호는 있지만 대상을 찾지 못한 경우는 빈손이 아님
    /// </summary>
    public bool IsEmpty { get { return _heldObject.Value.Equals(new NetworkObjectReference((NetworkObject)null)); } }

    /// <summary>
    /// 든 대상을 찾아 전달. 빈손이거나 대상을 찾지 못하면 false
    /// </summary>
    public bool TryGetHeldObject(out NetworkObject heldObject)
    {
        return _heldObject.Value.TryGet(out heldObject);
    }

    /*
    /// <summary>
    /// 든 대상을 저장하고 성공 여부를 반환. 호스트에서만 성공
    /// </summary>
    private bool TrySetHeldObject(NetworkObject target)
    {
        // 1. 호스트가 아니면 false 반환

        // 2. 빈손이 아니면 false 반환 (이미 다른 것을 들고 있음)

        // 3. target이 null이면 false 반환

        // 4. target이 생성(Spawn)되지 않았으면 false 반환

        // 5. target을 NetworkObjectReference로 바꿔 _heldObject.Value에 저장

        // 6. true 반환
    }
    */
}