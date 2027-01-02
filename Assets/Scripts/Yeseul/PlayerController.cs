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
    [SerializeField] private GameObject _bomb;
    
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
        PlayerPosToGridRpc();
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
        _bombInputAction.action.performed += CallInstallBomb;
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
        _bombInputAction.action.performed -= CallInstallBomb;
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
        
        if (!CanPlayerMove())
        {
            Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
            transform.position += direction * _playerData._playerSpeed * Time.deltaTime;
            PlayerPosToGridRpc(); // 이동한 포지션 그리드에 기록.
            
            Debug.Log($"PlayerController : 플레이어 그리드 위치 - {_currentPlayerGridPos}");
            
            if(_moveInput != Vector2.zero) transform.rotation = Quaternion.LookRotation(direction);
        }
    }
    
    // ----갈 수 없는 칸이 앞에 있을 때 (모서리쪽) 시각적으로 더 갈 수 있는데 막힌 것 처럼 보임. -> 멈춤 기준이 되는 포지션값이 따로 있어야할 것 같다.
    /// <summary>
    /// 다음 블록으로 갈 수 있는지 체크
    /// </summary>
    /// <returns></returns>
    private bool CanPlayerMove() 
    {
        Vector3 temp = transform.position;
        Vector3 prev = temp += new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
        
        _frontPlayerGridPos = GridManager.Instance.WorldToCell(prev); // 가고싶은 위치
        
       // return GridManager.Instance.IsCanPlayerMove(_currentPlayerGridPos ,_frontPlayerGridPos);
       return GridManager.Instance.IsMoveBlocked(_frontPlayerGridPos);
    }

    // 플레이어 위치값 그리드에 기록.
    [Rpc(SendTo.ClientsAndHost)]
    private void PlayerPosToGridRpc()
    {
        Vector2Int prev = _currentPlayerGridPos;
        _currentPlayerGridPos = GridManager.Instance.WorldToCell(transform.position); // 플레이어 현재 위치 칸으로 변환
        
        bool temp = GridManager.Instance.GetContainedObject(_currentPlayerGridPos).Contains(gameObject);
        if (!temp)
        {
            GridManager.Instance.AddCell(gameObject, _currentPlayerGridPos); // 해당 칸에 플레이어 추가
            GridManager.Instance.RemoveCell(gameObject, prev); // 이전 위치값에서 플레이어 삭제
        }
    }
    //======================================================
    /// <summary>
    /// Spacebar 키 눌렸을 떼_ 폭탄 키 눌렸을 때
    /// </summary>
    /// <param name="ctx"></param>
    private void CallInstallBomb(InputAction.CallbackContext ctx)
    {
        if(!_playerData._canPlayerInstall || !IsOwner) return;
        
        PlayerBombMotion();
        InstallBombRpc();
    }
    
   /// <summary>
   /// 폭탄 생성 및 그리드에 위치 업데이트
   /// </summary>
    [Rpc(SendTo.ClientsAndHost)]
    private void InstallBombRpc()
    {
        //------ 폭탄에 폭탄이 있다면 놓기 불가 아직 구현 전임
        Vector3 bombPos = GridManager.Instance.CellToWorld(_currentPlayerGridPos);
        GameObject tempBomb = Instantiate(_bomb, bombPos, Quaternion.identity);
        
        // 폭탄에 생성자 + 폭탄 파워 + 마지막 접촉자 기록
        Bomb temp = tempBomb.GetComponent<Bomb>();
        temp._lastHandler = _client;
        temp._bombPawer = _playerData._playerBombPawer;
        temp._makerPlayer = _client;
        
        /*// 그리드에 위치값 업데이트
        GridManager.Instance.AddCell(tempBomb, _currentPlayerGridPos);*/
        
        if(!IsOwner) return;
        _playerData._playerBombCount--;
    }
    
    private void PlayerBombMotion()
    {
        if(!IsOwner) return;
        // ------폭탄 설치 동작 애니메이션 + 효과음 재생
    }
}
