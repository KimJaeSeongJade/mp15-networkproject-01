using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 플레이어가 "기절 + 바닥"일 때 칸의 이동과 폭발의 막힘 상태 갱신
/// 생존 상태와 위치 상태를 함께 봐야 해서 PlayerLife, Carriable과 분리
/// </summary>
public class PlayerBlockUpdater : NetworkBehaviour
{
  private PlayerLife _playerLife;
  private Carriable _carriable;
  private CellBlocker _cellBlocker;

  private void Awake()
  {
    CacheComponents();
  }

  private void OnEnable()
  {
    BindStatesChangeEvents();
  }

  public override void OnNetworkSpawn()
  {
    UpdateBlockState();
  }

  private void OnDisable()
  {
    UnbindStatesChangeEvents();
  }

  private void CacheComponents()
  {
    _playerLife = GetComponent<PlayerLife>();
    _carriable = GetComponent<Carriable>();
    _cellBlocker = GetComponent<CellBlocker>();
  }

  private void BindStatesChangeEvents()
  {
    _playerLife.StateChanged += OnLifeStateChanged;
    _carriable.StateChanged += OnCarryStateChanged;

  }

  private void UnbindStatesChangeEvents()
  {
    _playerLife.StateChanged -= OnLifeStateChanged;
    _carriable.StateChanged -= OnCarryStateChanged;
  }

  private void OnLifeStateChanged(LifeState fromState,LifeState toState)
  {
    UpdateBlockState();
  }

  private void OnCarryStateChanged(CarryState fromState,CarryState toState)
  {
    UpdateBlockState();
  }

  private void UpdateBlockState()
  {
    bool shouldBlock = 
      (_playerLife.State == LifeState.Stunned) && (_carriable.State == CarryState.Grounded);
    
    _cellBlocker.SetMovementBlock(shouldBlock);
    _cellBlocker.SetExplosionBlock(shouldBlock);
  }
  
  
}
