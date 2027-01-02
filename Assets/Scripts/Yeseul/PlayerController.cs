using System;
using System.Linq;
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
    
    [Header("Input System Binding")]
    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _bombInputAction;
    [SerializeField] private InputActionReference _interactInputAction;
    [SerializeField] private InputActionReference _throwInputAction;
    
    [Header("Bomb")]
    [SerializeField] private NetworkObject _bomb;
    [SerializeField] private Transform _bombCreatPos;
    
    private Vector2 _moveInput;
    private NetworkObject _client;
    
    private Vector2Int _currentPlayerGridPos;
    private Vector2Int _frontPlayerGridPos;

    /// <summary>
    /// 상호작용, 던지기 아래 이벤트 구독해 사용해주시면 됩니다.
    /// </summary>
    public event Action OnInteractEvent;
    public event Action OnThrowEvent;
    
    public override void OnNetworkSpawn()
    {
        if(!IsOwner) return;
        BindInputEvents();
        // PlayerPosToGridRpc();
        _client = NetworkObject;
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
        _interactInputAction.action.Enable();
        _throwInputAction.action.Enable();
        _moveInputAction.action.performed += ReadInput;
        _moveInputAction.action.canceled += StopInput;
        _bombInputAction.action.performed += CallInstall;
        _interactInputAction.action.performed += InteractEvent;
        _throwInputAction.action.performed += ThrowEvent;
    }

    private void UnbindInputEvents()
    {
        _moveInputAction.action.Disable();
        _bombInputAction.action.Disable();
        _interactInputAction.action.Disable();
        _throwInputAction.action.Disable();
        _moveInputAction.action.performed -= ReadInput;
        _moveInputAction.action.canceled -= StopInput;
        _bombInputAction.action.performed -= CallInstall;
        _interactInputAction.action.performed -= InteractEvent;
        _throwInputAction.action.performed -= ThrowEvent;
    }
    private void InteractEvent(InputAction.CallbackContext ctx) => OnInteractEvent?.Invoke();
    private void ThrowEvent(InputAction.CallbackContext ctx) => OnThrowEvent?.Invoke();
    
    private void ReadInput(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void StopInput(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    
    /// <summary>
    /// 기본 이동
    /// </summary>
    private void Movement()
    { 
        if(!IsOwner) return;
        if (_carryState.State != CarryState.Grounded ||
            _playerLife.State != LifeState.Normal || _moveInput == Vector2.zero) return;
        
        if (CanPlayerMove())
        {
            Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
            transform.position += direction * _playerData._playerSpeed * Time.deltaTime;
            //  PlayerPosToGridRpc(); // 이동한 포지션 그리드에 기록.
            
            if(_moveInput != Vector2.zero) transform.rotation = Quaternion.LookRotation(direction);
        }
    }
    
    // 모서리칸 살짝만 닿아도 마지막칸에서 추가로 이동하려 하고 있는것으로 판명되어서 시각적으로 마지막칸에 진입하지 못함.
    private bool CanPlayerMove() 
    {
        Vector3 temp = transform.position;
        Vector3 prev = temp += new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
        _frontPlayerGridPos = GridManager.Instance.WorldToCell(prev);
        
        _currentPlayerGridPos = GridManager.Instance.WorldToCell(transform.position);
        return GridManager.Instance.IsCanPlayerMove(_currentPlayerGridPos,_frontPlayerGridPos);
    }

    // 플레이어 위치값 그리드에 기록.
    [Rpc(SendTo.ClientsAndHost)]
    private void PlayerPosToGridRpc()
    {
        Vector2Int prev = _currentPlayerGridPos;
        _currentPlayerGridPos = GridManager.Instance.WorldToCell(transform.position); // 플레이어 현재 위치 칸으로 변환
        
        bool temp = GridManager.Instance.GetContainedObject(_currentPlayerGridPos).Contains(gameObject);
        if (temp) return;
        
        GridManager.Instance.AddCell(gameObject, _currentPlayerGridPos); // 해당 칸에 플레이어 추가
        GridManager.Instance.RemoveCell(gameObject, prev); // 이전 위치값에서 플레이어 삭제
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
        NetworkObject tempBomb = Instantiate(_bomb, _bombCreatPos.position, Quaternion.identity);
        Bomb temp = tempBomb.GetComponent<Bomb>();
        temp._lastHandler = _client;
        temp._bombPawer = _playerData._playerBombPawer;
        temp._makerPlayer = _client;
        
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
