using Unity.Netcode;
using UnityEngine;

public class PlayerData : NetworkBehaviour
{
   public float _basePlayerSpeed;
   public int _baseBombCount;
   public int _baseBombPawer;

   public float _itemPlayerSpeed;
   public int _itemBombCount;
   public int _itemBombPawer;
   
   public CarryState _playerCarryState;
   public LifeState _playerLifeState;

   private void Start() => InitPlayerData();

   private void InitPlayerData()
   {
      _playerCarryState = CarryState.Grounded;
      _playerLifeState = LifeState.Normal;
   }
}
