using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : NetworkBehaviour
{
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private InputActionReference _moveAction;
    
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
        _moveAction.action.performed += ReadInput;
        _moveAction.action.canceled += StopInput;
    }

    private void UnbindInputEvents()
    {
        _moveAction.action.Disable();
        _moveAction.action.performed -= ReadInput;
        _moveAction.action.canceled -= StopInput;
    }
    
    private void ReadInput(InputAction.CallbackContext ctx) => _moveInput = ctx.ReadValue<Vector2>();
    private void StopInput(InputAction.CallbackContext ctx) => _moveInput = Vector2.zero;
    
    private void Movement()
    { 
        if(!IsOwner) return;
        if (_playerData._playerCarryState != CarryState.Grounded ||
            _playerData._playerLifeState != LifeState.Normal) return;
        
            Vector3 direction = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
            transform.position += direction * _playerData._playerSpeed * Time.deltaTime;
            
            if(_moveInput != Vector2.zero) transform.rotation = Quaternion.LookRotation(direction);
    }
}
