using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Bomb : NetworkBehaviour, ICarriable
{
    [SerializeField] private Carriable _carryState;
    [SerializeField] private float _lifeTime;
    
    private bool _bombTimeOut;
    public int _bombPawer;
    public NetworkObject _lastPicker;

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
        if(!_bombTimeOut || _carryState.State != CarryState.Grounded) return;
        // 폭발 줄기따라 폭발하는 이펙트 
        // 폭탄 그리드 내 삭제 
        // 폭탄에 닿는 블록들 그리드 내 삭제
    }

    // 폭탄이 폭탄에 닿았을 때
    
    //==============================================================================

    public bool CanBePickedUp(NetworkObject picker)
    {
        picker.TryGetComponent(out PlayerData playerData);
        if (playerData._haveGloves && _carryState.State == CarryState.Grounded) return true;
        
        return false;
    }

    public void OnPickedUp(NetworkObject picker)
    {
        _lastPicker = picker; // 이 정보를 어떻게 모두에게 전달하지?
    }

    public void OnArrived(Vector3Int cell, NetworkObject mover)
    {
    }

    /*[Rpc(SendTo.ClientsAndHost)]
    private void PickUpRpc(NetworkObject picker)
    {
        _lastPicker = picker;
    }*/
}
