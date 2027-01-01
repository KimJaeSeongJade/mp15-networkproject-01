using UnityEngine;
using System;
using Unity.Netcode;
using System.Collections;

/// <summary>
/// 플레이어의 생존 상태를 저장 및 전환
/// </summary>
public class PlayerLife : NetworkBehaviour
{
    [SerializeField] private float _stunTimeLimit = 15;
    private Coroutine _stunTimer;
    private NetworkVariable<LifeState> _state = new NetworkVariable<LifeState>(LifeState.Normal);
    
    public LifeState State { get { return _state.Value; } }
    
    /// <summary>
    /// 연출, 기절상태의 이동,폭발 제약처럼 생존 상태에 반응하는 기능을
    /// PlayerLife가 몰라도 되도록 이벤트로 분리
    /// </summary>
    public event Action <LifeState, LifeState> StateChanged;

    /// <summary>
    /// 플레이어가 기절할 때 [1.데미지를 입은사람]과 [2.폭탄을 다룬 사람]을 순서대로 게임매니저 쪽으로 넘김
    /// </summary>
    public event Action<NetworkObject, NetworkObject> PlayerStunned;
    
    /// <summary>
    /// 플레이어가 탈락할 때 탈락한 플레이어를 게임매니저 쪽으로 넘김
    /// </summary>
    public event Action<NetworkObject> PlayerEliminated;
    
    public override void OnNetworkSpawn()
    {
        BindNetworkStateEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkStateEvents();
        StopStunTimer();
    }
    
    private void BindNetworkStateEvents()
    {
        _state.OnValueChanged += OnStateChanged;
    }

    private void UnbindNetworkStateEvents()
    {
        _state.OnValueChanged -= OnStateChanged;
    }
    
    private void OnStateChanged(LifeState fromState,  LifeState toState)
    {
        StateChanged?.Invoke(fromState, toState);
    }

    public void Stun(NetworkObject bombHandler)
    {
        if (TryChangeState(LifeState.Stunned))
        {
            _stunTimer = StartCoroutine(CountStunTime());
            PlayerStunned?.Invoke(NetworkObject, bombHandler);
        }
    }

    public void Revive()
    {
        if (TryChangeState(LifeState.Normal))
        {
            StopStunTimer();
        }
    }

    private void Eliminate()
    {
        if(TryChangeState(LifeState.Eliminated))
        {
            PlayerEliminated?.Invoke(NetworkObject);
        }
        
    }

    /// <summary>
    /// 제한 시간, 이벤트 처리 등을 위해 bool 반환
    /// </summary>
    private bool TryChangeState(LifeState nextState)
    {
        if (!IsServer) return false;    // 상태 전환은 호스트에서만
        if (!CanChangeState(_state.Value, nextState)) return false;
        _state.Value = nextState;
        return true;
    }
    
    // 실제 전환이 이루어져야하는 경우를 제외하고는 상태 전이를 허용하지 않음
    // 막히는 예시: 기절에서 다시 기절 상태로 변하는 경우
    private bool CanChangeState(LifeState currentState, LifeState nextState)
    {
        if (currentState == LifeState.Normal && nextState == LifeState.Stunned) return true;
        if (currentState == LifeState.Stunned && nextState == LifeState.Normal) return true;
        if (currentState == LifeState.Stunned && nextState == LifeState.Eliminated) return true;
        return false;
    }

    private IEnumerator CountStunTime()
    {
        yield return new WaitForSeconds(_stunTimeLimit);
        Eliminate();
    }

    private void StopStunTimer()
    {
        if (_stunTimer == null) return;
        StopCoroutine(_stunTimer);
        _stunTimer = null;
    }
}
