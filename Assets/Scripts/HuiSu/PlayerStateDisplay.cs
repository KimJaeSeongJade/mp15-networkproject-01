using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 플레이어의 생존상태에 따른 연출 담당
/// </summary>
public class PlayerStateDisplay : NetworkBehaviour
{
    [SerializeField] private Color _stunnedStateColor = Color.yellow;
    [SerializeField] private Color _eliminatedStateColor = Color.red;
    private Color _defaultColor;
    private Material _material;
    private PlayerLife _playerLife;
    
    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindPlayerLifeEvents();
    }

    public override void OnNetworkSpawn()
    {
        ChangeMaterialColor(_playerLife.State);
    }

    private void OnDisable()
    {
        UnbindPlayerLifeEvents();
    }

    // 생성한 머티리얼 직접 제거
    // NetworkBehaviour를 상속하므로 OnDestroy의 형태를 바꿔야함
    public override void OnDestroy()
    {
        Destroy(_material);
        base.OnDestroy();   // 부모 클래스의 정리도 함께 실행
    }
 

    private void BindPlayerLifeEvents()
    {
        _playerLife.StateChanged += OnLifeStateChanged;
    }

    private void UnbindPlayerLifeEvents()
    {
        _playerLife.StateChanged -= OnLifeStateChanged;
    }

    private void CacheComponents()
    {
        _playerLife = GetComponent<PlayerLife>();
        _material = GetComponent<MeshRenderer>().material;
        _defaultColor = _material.color;
    }
    
    
    private void OnLifeStateChanged(LifeState fromState, LifeState toState)
    { 
        Debug.Log($"PlayerStateDisplay: {_playerLife.OwnerClientId}의 상태 변경 - {fromState} -> {toState} 상태 전환 연출 적용");
        ChangeMaterialColor(toState);
    }
    
    private void ChangeMaterialColor(LifeState toState)
    {
        switch (toState)
        {
            case LifeState.Stunned:
                _material.color = _stunnedStateColor;
                break;
            case LifeState.Eliminated:
                _material.color = _eliminatedStateColor;
                break;
            case LifeState.Normal:
                _material.color = _defaultColor;
                break;
        }
    }
}
