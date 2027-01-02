using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarriableTester : NetworkBehaviour
{
   private Carriable _carriable;

   private void Awake()
   {
      CacheComponents();
   }

   private void CacheComponents()
   {
      _carriable = GetComponent<Carriable>();
   }

   private void Update()
   {
      ReadInput();
   }

   private void ReadInput()
   {
      if (Keyboard.current.digit1Key.wasPressedThisFrame)
      {
         LogState(_carriable.GroundedToCarried());
      }

      if (Keyboard.current.digit2Key.wasPressedThisFrame)
      {
         LogState(_carriable.CarriedToGrounded());
      }

      if (Keyboard.current.digit3Key.wasPressedThisFrame)
      {
         LogState(_carriable.CarriedToFlying());
      }

      if (Keyboard.current.digit4Key.wasPressedThisFrame)
      {
         _carriable.SendMessage("FlyingToGrounded");
         Debug.Log($"CarriableTester: {OwnerClientId}({name})의 현재상태 - [{_carriable.State}]");
      }

      if (Keyboard.current.digit5Key.wasPressedThisFrame)
      {
         if(IsServer) NetworkObject.Despawn();
      }
   }
   
   private void LogState(bool value)
   {
      Debug.Log($"CarriableTester: [{value}]{OwnerClientId}({name})의 현재상태 - [{_carriable.State}]");
   }
}
