using System;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMovment : NetworkBehaviour
{
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _bombInputAction;
    [SerializeField] private InputActionReference _InteractAction;
    [SerializeField] private NetworkObject _bomb;
    [SerializeField] private PlayerLife _playerLife;
    [SerializeField] private Carriable _carryState;
    
    private Vector2 _moveInput;

    public override void OnNetworkSpawn()
    {
        if(!IsOwner) return;
        BindInputEvents();
    }
    public override void OnNetworkDespawn()
    {
        if(!IsOwner) return;
        UnbindInputEvents();
    }
    
    private void Update() => Movement();
    
    private void BindInputEvents()
    {
        _moveInputAction.action.Enable();
        _moveInputAction.action.Enable();
        _moveInputAction.action.performed += ReadInput;
        _moveInputAction.action.canceled += StopInput;
        _bombInputAction.action.performed += CallInstallBomb;
    }

    private void UnbindInputEvents()
    {
        _moveInputAction.action.Disable();
        _bombInputAction.action.Disable();
        _moveInputAction.action.performed -= ReadInput;
        _moveInputAction.action.canceled -= StopInput;
        _bombInputAction.action.performed -= CallInstallBomb;
    }
    
    private void ReadInput(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void StopInput(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    
    /// <summary>
    /// 기본 이동
    /// </summary>
    private void Movement()
    { 
        if(!IsOwner) return;
        if (_carryState.State != CarryState.Grounded ||
            _playerLife.State != LifeState.Normal) return;
        
            Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
            transform.position += direction * _playerData._playerSpeed * Time.deltaTime;
            
            if(_moveInput != Vector2.zero) transform.rotation = Quaternion.LookRotation(direction);
    }

    private void PlayerPosToGrid()
    {
        // 플레이어의 현재 위치값 호스트에 보고
        // 이동을 원할 때 플레이어 현재 위치 + 이동방향에 장애물이 있는지 판별
        // 장애물 있을시 이동 막힘 구현
    }

    //======================================================
    
    private void CallInstallBomb(InputAction.CallbackContext ctx)
    {
        if(!IsOwner || !_playerData._canPlayerInstall) return;
        // 호스트에 설치 요청 보내기
        // 폭탄 설치 애니메이션 + 효과음 재생
    }

    private void InstallBomb()
    {
        // 서버만 하기
        // 해당칸에 폭탄이 있는지 여부 확인
        // 요청한 클라이언트 위치에 폭탄 생성 + 스폰
        // 설치가 되었다면 요청한 클라이언트 폭탄 개수 -1
    }
}
