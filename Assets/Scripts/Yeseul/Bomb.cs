using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Bomb : NetworkBehaviour, ICarriable, IExplodable
{
    [SerializeField] private Carriable _carryState;
    [SerializeField] private float _lifeTime;
    [SerializeField] private GameObject _bombEffecter;
    
    public bool _bombTimeOut;
    public int _bombPawer;
    public NetworkObject _lastHandler;
    public NetworkObject _makerPlayer;
    private Vector2Int _bombGridPos;


    private void OnEnable()
    {
        SetCount();
        SetGridPosRpc();
    }
    private void Update() => Explosion();

    //===============================================아래 : 기본 세팅
    
    // 서버에서 폭탄 카운트 재기
    private void SetCount()
    {
        if (!IsServer) return;
        StartCoroutine(CountLifeTime());
    }
    private IEnumerator CountLifeTime()
    {
        yield return new WaitForSeconds(_lifeTime);
        CanExplosionRpc();
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void CanExplosionRpc() => _bombTimeOut = true;

    // 폭탄 위치 그리드에 업데이트
    [Rpc(SendTo.ClientsAndHost)]
    private void SetGridPosRpc()
    {
        _bombGridPos = GridManager.Instance.WorldToCell(gameObject.transform.position);
        GridManager.Instance.AddCell(gameObject,_bombGridPos);
    }
    
    //===============================================아래 : 폭발
  
    private void Explosion()
    {
        if (_bombTimeOut && _carryState.State == CarryState.Carried)
        {
            //------ 바닥에 떨어뜨리기/ 이건 희수님이 구현하시나요?
        }

        if(!_bombTimeOut || _carryState.State != CarryState.Grounded) return;

        BombEffectRpc();
        
        //------- 이 부분.. 테스트 필요
        _makerPlayer.GetComponent<PlayerData>()._playerBombCount++;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void BombEffectRpc()
    {
        // -----폭발 위력 사이즈 따라 시각적 이펙트 + 해당 그리드 칸 내 오브젝트 수집 => OnExploded 효과적용
        // temp = Instantiate(_bombEffecter, 그리드 현재 좌표 + 위아래좌우로 폭발 위력 사이즈 그리드 포지션에 (순차적으로?)생성 );
        // temp에 폭발 효과 구현하기
        GridManager.Instance.RemoveCell(gameObject, _bombGridPos);
        Destroy(gameObject);
    }
    //==============================================================================아래 : ICarriable 구현

    public bool CanBePickedUp(NetworkObject picker)
    {
        picker.TryGetComponent(out PlayerData playerData);
        if (playerData._haveGloves && _carryState.State == CarryState.Grounded && !_bombTimeOut) return true;
        
        return false;
    }

    public void OnPickedUp(NetworkObject picker)
    {
        PickUpRpc(picker);
        
        // 폭탄 들고 이동할 시 _bomGridPos도 업데이트 부탁드립니다.
        GridManager.Instance.RemoveCell(gameObject, _bombGridPos);
    }

    public void OnArrived(Vector2Int cell, NetworkObject mover)
    {
    }
    
    public void OnExploded(NetworkObject lastHandler)
    {
        CanExplosionRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void PickUpRpc(NetworkObjectReference ojRef)
    {
        if(!ojRef.TryGet(out NetworkObject picker)) return;
        _lastHandler = picker;
    }
}
