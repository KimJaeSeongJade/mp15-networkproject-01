using System;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private PlayerData _playerData; 
    [SerializeField] private PlayerLife _playerLife;
    [SerializeField] private Carriable _carryState;
    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _bombInputAction;
    [SerializeField] private InputActionReference _InteractAction;
    [SerializeField] private NetworkObject _bomb;
    [SerializeField] private Transform _bombPos;
    
    private Vector2 _moveInput;
    private NetworkObject _Client;
    
    public override void OnNetworkSpawn()
    {
        if(!IsOwner) return;
        BindInputEvents();
        _Client = NetworkObject;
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
        _bombInputAction.action.Enable();
        _moveInputAction.action.performed += ReadInput;
        _moveInputAction.action.canceled += StopInput;
        _bombInputAction.action.performed += CallInstall;
    }

    private void UnbindInputEvents()
    {
        _moveInputAction.action.Disable();
        _bombInputAction.action.Disable();
        _moveInputAction.action.performed -= ReadInput;
        _moveInputAction.action.canceled -= StopInput;
        _bombInputAction.action.performed -= CallInstall;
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
        // 플레이어의 현재 위치값 모든 클라이언트에 보고
        // 이동을 원할 때 플레이어 현재 위치 + 이동방향에 장애물이 있는지 판별
        // 장애물 있을시 이동 막힘 구현
    }

    //======================================================
    private void CallInstall(InputAction.CallbackContext ctx)
    {
        if(!_playerData._canPlayerInstall) return;
        BombEffect();
        InstallBombRpc();
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void InstallBombRpc()
    {
        /*if ( 해당 그리드칸에 폭탄이 있다면)
        {
            Debug.Log("Player Movment : 이미 다른 폭탄이 설치되어있습니다.");
            return;
        }*/

        // 폭탄 생성 위치 나중에 변경 -> 플레이어 위치 그리드 내 포지션으로
        NetworkObject tempBomb = Instantiate(_bomb, _bombPos.position, Quaternion.identity);
        Bomb temp = tempBomb.GetComponent<Bomb>();
        temp._lastHandler = _Client;
        temp._bombPawer = _playerData._playerBombPawer;
        temp._makerPlayer = _Client;
        
        // 폭탄 그리드 위치정보 전달 -> 이것도 각자 그리드 가지고있게하기로 함.
        
        if(!IsOwner) return;
        _playerData._playerBombCount--;
    }
    
    private void BombEffect()
    {
        if(!IsOwner) return;
        // 폭탄 설치 동작 애니메이션 + 효과음 재생
    }
}
