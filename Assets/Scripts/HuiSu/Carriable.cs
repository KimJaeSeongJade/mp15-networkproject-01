using Unity.Netcode;
using System;
using UnityEngine;
/// <summary>
/// 들고 던질 수 있는 물체의 위치 상태 저장 및 상태 전환 담당
/// 물체 프리팹에 붙이고 인스펙터에서 물체의 종류 선택해야 함
/// </summary>
public class Carriable : NetworkBehaviour
{
    [SerializeField] private CarriableType _carriableType;
    private NetworkVariable<CarryState> _state = new NetworkVariable<CarryState>(CarryState.Grounded);
    
    public CarryState State {get {return _state.Value;} }
    /// <summary>
    /// 플레이어, 아이템, 폭탄은 위치상태 변화에 따른 처리가 모두 다름
    /// 물체마다 다른 반응을 직접 호출하지 않고 이벤트로 분리
    /// </summary>
    public event Action <CarryState, CarryState> StateChanged;
    
    public override void OnNetworkSpawn()
    {
        BindNetworkStateEvents();
        CheckType();
        LogState();
    }

    public override void OnNetworkDespawn()
    {
       UnbindNetworkStateEvents();
    }

    private void BindNetworkStateEvents()
    {
        _state.OnValueChanged += OnStateChanged;
    }

    private void UnbindNetworkStateEvents()
    {
        _state.OnValueChanged -= OnStateChanged;
    }

    private void OnStateChanged(CarryState fromState, CarryState toState)
    {
        StateChanged?.Invoke(fromState, toState);
    }
    
    private void CheckType()
    {
        if (_carriableType == CarriableType.None)
        {
            Debug.LogError($"Carriable: {this.name} 물체 타입이 인스펙터에서 설정되지 않았습니다");
        }
    }

    private void LogState()
    {
        Debug.Log($"Carriable: [{_carriableType}]{OwnerClientId}의 현재 상태 - {_state.Value}");
    }

    /// <summary>
    /// 물체를 들었을 때
    /// </summary>
    public bool GroundedToCarried()
    {
        return TryChangeState(CarryState.Grounded, CarryState.Carried);
    }

    /// <summary>
    /// 물체가 내려놓아졌을 때
    /// </summary>
    /// <returns></returns>
    public bool CarriedToGrounded()
    {
        return TryChangeState(CarryState.Carried, CarryState.Grounded); 
    }
    
    /// <summary>
    /// 물체를 던졌을 때
    /// </summary>
    /// <returns></returns>
    public bool CarriedToFlying()
    {
        return TryChangeState(CarryState.Carried, CarryState.Flying); 
    }
    
    /// <summary>
    /// 물체가 착지했을 때
    /// </summary>
    /// <returns></returns>
    private bool FlyingToGrounded()
    {
        return TryChangeState(CarryState.Flying, CarryState.Grounded); 
    }

    /// <summary>
    /// 현재 상태가 fromState일 때만 toState로 변경하고 성공 여부를 반환. 호스트에서만 성공
    /// 예시: 두 명이 같은 아이템을 동시에 들 때, 나중에 처리된 요청은 무시되어야 함
    /// </summary>
    private bool TryChangeState(CarryState fromState, CarryState toState)
    {
        if (!IsServer) return false;
        if (_state.Value != fromState) return false;
        _state.Value = toState;
        return true;
    }
}
