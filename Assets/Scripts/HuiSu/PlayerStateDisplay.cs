using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 플레이어의 생존상태에 따른 연출 담당
/// </summary>
public class PlayerStateDisplay : NetworkBehaviour
{
    [SerializeField] private Color _stunnedStateColor = Color.yellow;
    private Color _defaultColor;
    private Material _material;
    private PlayerLife _playerLife;
    private Renderer[] _renderers;
    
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
        UpdateStateDisplay(_playerLife.State);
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
 
    private void CacheComponents()
    {
        _playerLife = GetComponent<PlayerLife>();
        _material = GetComponent<MeshRenderer>().material;
        _defaultColor = _material.color;
        _renderers = GetComponentsInChildren<Renderer>();
    }

    private void BindPlayerLifeEvents()
    {
        _playerLife.StateChanged += OnLifeStateChanged;
    }

    private void UnbindPlayerLifeEvents()
    {
        _playerLife.StateChanged -= OnLifeStateChanged;
    }
    
    private void OnLifeStateChanged(LifeState fromState, LifeState toState)
    { 
        Debug.Log($"PlayerStateDisplay: {_playerLife.OwnerClientId}의 상태 변경 - {fromState} -> {toState} 상태 전환 연출 적용");
        UpdateStateDisplay(toState);
    }
    
    private void UpdateStateDisplay(LifeState toState)
    {
        switch (toState)
        {
            case LifeState.Stunned:
                _material.color = _stunnedStateColor;
                break;
            case LifeState.Eliminated:
                HideRenderer();
                break;
            case LifeState.Normal:
                _material.color = _defaultColor;
                break;
        }
    }

    private void HideRenderer()
    {
        foreach(Renderer renderer in _renderers)
        {
            renderer.enabled = false;
        }
    }
}
