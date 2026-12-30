using UnityEngine;
using Unity.Netcode;

/// <summary>
/// 플레이어의 생존 상태를 저장 및 전환
/// </summary>
public class PlayerLife : NetworkBehaviour
{
    private NetworkVariable<LifeState> _lifeState = new NetworkVariable<LifeState>(LifeState.Normal);
    public LifeState LifeState { get { return _lifeState.Value; } }
    
    public void Stun()
    {
        TryChangeState(LifeState.Stunned);
    }

    public void Revive()
    {
        TryChangeState(LifeState.Normal);
    }

    private void Eliminate()
    {
        TryChangeState(LifeState.Eliminated);
    }

    /// <summary>
    /// 제한 시간, 이벤트 처리 등을 위해 bool 반환
    /// </summary>
    private bool TryChangeState(LifeState nextState)
    {
        if (!IsServer) return false;    // 상태 전환은 호스트에서만
        if (!CanChangeState(_lifeState.Value, nextState)) return false;
        _lifeState.Value = nextState;
        return true;
    }

    /// <summary>
    /// 실제 전환이 이루어져야하는 경우를 제외하고는 상태 전이를 허용하지 않음
    /// 막히는 예시: 기절에서 다시 기절 상태로 변하는 경우
    /// </summary>
    private bool CanChangeState(LifeState currentState, LifeState nextState)
    {
        if (currentState == LifeState.Normal && nextState == LifeState.Stunned) return true;
        if (currentState == LifeState.Stunned && nextState == LifeState.Normal) return true;
        if (currentState == LifeState.Stunned && nextState == LifeState.Eliminated) return true;
        return false;
    }
}
