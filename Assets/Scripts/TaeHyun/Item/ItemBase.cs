using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 모든 아이템의 공통 틀. 들고 던질 수 있는 물체의 규격(ICarriable)을 채우고, 사용했을 때의 순서를 정한다.
/// 아이템 종류마다 이 클래스를 상속해 ApplyEffect에 자기 효과만 작성하고, 종류별 프리팹에 붙인다.
/// </summary>
public abstract class ItemBase : NetworkBehaviour, ICarriable, IExplodable
{
    /// <summary>
    /// 아이템을 사용하고 효과가 실제로 적용됐는지 반환. 호스트에서만 성공
    /// 손을 비우고 아이템을 없애는 일은 하지 않으므로, 호출한 쪽에서 결과를 보고 이어서 처리한다
    /// </summary>
    /// <param name="user">아이템을 들고 사용한 사람</param>
    public bool Use(NetworkObject user)
    {
        // 효과는 능력치나 상대 상태를 바꾸므로 호스트만 결정한다. 종류마다 같은 확인을 반복하지 않도록 여기서 한 번만 한다.
        // IsSpawned: 이미 사용되어 사라진 아이템에 늦은 요청이 와서 효과가 두 번 적용되는 것을 막는다.
        if (!IsServer || !IsSpawned || user == null) return false;

        return ApplyEffect(user);
    }

    /// <summary>
    /// 아이템 종류별 효과. 효과를 적용했으면 true, 대상이 없는 등의 이유로 적용하지 못했으면 false를 반환
    /// </summary>
    // abstract: 내용 없이 형태만 정해 두고, 상속한 클래스가 반드시 작성하게 한다. 작성하지 않으면 컴파일 오류가 난다.
    // protected라서 외부에서는 Use로만 사용할 수 있고, 위의 호스트 확인을 건너뛸 수 없다.
    protected abstract bool ApplyEffect(NetworkObject user);

    // 아래 세 가지는 ICarriable 규격. 아이템은 조건도 반응도 없어 종류와 상관없이 모두 같다.

    /// <summary>
    /// 아이템은 누구나 항상 들 수 있음. 바닥에 있는지는 PlayerHand가 먼저 확인
    /// </summary>
    public bool CanBePickedUp(NetworkObject picker)
    {
        return true;
    }

    /// <summary>
    /// 들렸을 때 아이템이 할 일은 없음
    /// </summary>
    public void OnPickedUp(NetworkObject picker)
    {
    }

    /// <summary>
    /// 칸에 도착했을 때 아이템이 할 일은 없음. 위치 상태와 칸 기록은 Carriable이 처리
    /// </summary>
    public void OnArrived(Vector3Int cell, NetworkObject mover)
    {
    }

    public void OnExploded(NetworkObject lastHandler)
    {
        // 폭발에 맞았을 때 아이템은 사라진다. 폭발 범위 안에 있으면 폭발 처리에서 호출된다.
        // 폭발 처리에서 이미 IsSpawned를 false로 바꾸므로, 여기서 다시 Destroy하면 오류가 난다.
        if (IsServer && IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}
                                     