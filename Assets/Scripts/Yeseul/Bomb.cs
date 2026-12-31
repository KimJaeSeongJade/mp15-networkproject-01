using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Bomb : NetworkBehaviour, ICarriable, IExplodable
{
    [SerializeField] private Carriable _carryState;
    [SerializeField] private float _lifeTime;
    
    public bool _bombTimeOut;
    public int _bombPawer;
    public NetworkObject _lastHandler;
    public NetworkObject _makerPlayer;

    
    private void OnEnable()
    {
        if(!IsServer) return;
        StartCoroutine(CountLifeTime());
    }

    private void Update() => Explosion();
    
    private IEnumerator CountLifeTime()
    {
        yield return new WaitForSeconds(_lifeTime);
        CanExplosionRpc();
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void CanExplosionRpc() => _bombTimeOut = true;
    
    private void Explosion()
    {
        if (_bombTimeOut && _carryState.State == CarryState.Carried)
        {
            // 바닥에 떨어뜨리기
        }

        if(!_bombTimeOut || _carryState.State != CarryState.Grounded) return;
        
        Debug.Log("Bomb : 폭발");
        _makerPlayer.GetComponent<PlayerData>()._playerBombCount++;
        
        // 폭발 줄기따라 폭발하는 이펙트 
        // 폭탄 그리드 내 삭제 + 오브젝트 삭제
        // 폭탄에 닿는 블록들 수집 -> OnExploded  호출
        // 플레이어 처치시 마지막으로 닿은 사람 점수 올리기 -> 이건 어디에서?
    }

    //==============================================================================

    public bool CanBePickedUp(NetworkObject picker)
    {
        picker.TryGetComponent(out PlayerData playerData);
        if (playerData._haveGloves && _carryState.State == CarryState.Grounded && !_bombTimeOut) return true;
        
        return false;
    }

    public void OnPickedUp(NetworkObject picker)
    {
        PickUpRpc(picker);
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
