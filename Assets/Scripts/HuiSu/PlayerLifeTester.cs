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

    private void CacheComponents()
    {
        _PlayerLife = GetComponent<PlayerLife>();
    }

    private void Update()
    {
        ReadInput();
    }

    private void ReadInput()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            LogState();
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            _PlayerLife.Stun();
            LogState();
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (!IsServer) return;
            _PlayerLife.Revive();
            LogState();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (!IsServer) return;
             SendMessage("Eliminate");
        }
        
    }

    private void LogState()
    {
        Debug.Log($"PlayerLifeTester: {OwnerClientId}의 현재상태 - [{_PlayerLife.LifeState}]");
    }
}
