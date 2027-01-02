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
    
    // 아직 좌표에 기록되지 않은 상태(null)를 구분하기위해 nullable 사용
    private Vector2Int? _recordedCell;
    
    public CarryState State => _state.Value;
    public CarriableType Type => _carriableType;
    /// <summary>
    /// 플레이어, 아이템, 폭탄은 위치상태 변화에 따른 처리가 모두 다름
    /// 물체마다 다른 반응을 직접 호출하지 않고 이벤트로 분리
    /// </summary>
    public event Action <CarryState, CarryState> StateChanged;
    
    public override void OnNetworkSpawn()
    {
        BindNetworkStateEvents();
        CheckType();
        RecordSpawnCell();
    }

    public override void OnNetworkDespawn()
    {
       UnbindNetworkStateEvents();
       RemoveFromGrid();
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

    // 물체 생성시 초기위치값을 기록
    private void RecordSpawnCell()
    {
        if (GridManager.Instance == null)
        {
            Debug.LogWarning($"Carriable: {gameObject.name} - GridManager가 없어 칸을 기록하지 못했습니다.");
            return;
        }
        Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);
        AddToGrid(cell);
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

    private void AddToGrid(Vector2Int cell)
    {
        GridManager.Instance.AddCell(gameObject, cell);
        _recordedCell = cell;
        Debug.Log($"Carriable: 호스트[{IsServer}] {gameObject.name}가 {_recordedCell} 좌표에 기록됨");
    }

    private void RemoveFromGrid()
    {
        if (_recordedCell == null) return;
        if (GridManager.Instance == null) return;
        
        GridManager.Instance.RemoveCell(gameObject, _recordedCell.Value);
        Debug.Log($"Carriable: 호스트[{IsServer}] {gameObject.name}가 {_recordedCell} 좌표에서 삭제됨");
        Debug.Log($"Carriable: 호스트[{IsServer}] 좌표에 남은 물체 수 [{GridManager.Instance.GetContainedObject(_recordedCell.Value).Count}]");
        _recordedCell = null;
    }
}
