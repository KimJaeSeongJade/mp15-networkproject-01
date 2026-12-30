using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _bombAction;
    
    private Vector2 _moveInput;

    public override void OnNetworkSpawn()
    {
        if(!IsOwner) return;
        BindInputEvents();
    }

    public override void OnNetworkDespawn()
    {
        if(!IsOwner) return;
        UnbindInputEvents();
    }
    
    private void Update()
    {
        Movement();
    }

    private void BindInputEvents()
    {
        
        _moveAction.action.Enable();
        _bombAction.action.Enable();
        _moveAction.action.performed += ReadInput;
        _moveAction.action.canceled += InputCanceled;
    }

    private void UnbindInputEvents()
    {
        _moveAction.action.Disable();
        _bombAction.action.Disable();
        _moveAction.action.performed -= ReadInput;
        _moveAction.action.canceled -= InputCanceled;
    }
    
    private void ReadInput(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void InputCanceled(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    
    private void Movement()
    { 
        if(!IsOwner) return;
        if (PlayerDataManager.Instance._playerCarryState == CarryState.Grounded &&
            PlayerDataManager.Instance._playerLifeState == LifeState.Normal)
        {
            // 효과 발동시 아래 식에 추가
            float _playerSpeed = PlayerDataManager.Instance._basePlayerSpeed; 
            Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
            transform.position += direction * _playerSpeed * Time.deltaTime;
            
            if(_moveInput != Vector2.zero) transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
