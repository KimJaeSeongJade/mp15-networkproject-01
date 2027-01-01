using Unity.Netcode;
using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerLifeTester : NetworkBehaviour
{
    private PlayerLife _PlayerLife;
    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindPlayerLifeEvents();
    }
    
    private void Update()
    {
        ReadInput();
    }

    private void OnDisable()
    {
        UnbindPlayerLifeEvents();
    }
    
    private void CacheComponents()
    {
        _PlayerLife = GetComponent<PlayerLife>();
    }

    private void BindPlayerLifeEvents()
    {
        _PlayerLife.PlayerStunned += OnPlayerStunned;
        _PlayerLife.PlayerEliminated += OnPlayerEliminated;
    }

    private void UnbindPlayerLifeEvents()
    {
        _PlayerLife.PlayerStunned -= OnPlayerStunned;
        _PlayerLife.PlayerEliminated -= OnPlayerEliminated;
    }

    private void OnPlayerStunned(NetworkObject victim, NetworkObject bombHandler)
    {
        if (bombHandler == null)
        {
            Debug.Log($"PlayerLifeTester: 폭탄 소유자 - [없음], 기절 대상 - [{victim.OwnerClientId}]");
            return;
        }

        Debug.Log($"PlayerLifeTester: 폭탄 소유자 - [{bombHandler.OwnerClientId}], 기절 대상 - [{victim.OwnerClientId}]");
    }

    private void OnPlayerEliminated(NetworkObject player)
    {
        Debug.Log($"PlayerLifeTester: {player.OwnerClientId} {_PlayerLife.State}");
    }

    private void ReadInput()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            _PlayerLife.Stun(NetworkManager.LocalClient.PlayerObject);
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (!IsServer) return;
            _PlayerLife.Revive();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (!IsServer) return;
             _PlayerLife.SendMessage("Eliminate");
        }
        
        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            _PlayerLife.Stun(null);
        }
        
    }

}
