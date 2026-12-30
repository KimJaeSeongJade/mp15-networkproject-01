using Unity.Netcode;
using UnityEngine;

public class PlayerData : NetworkBehaviour
{
   // 기본 능력치
   private const float BASE_SPEED = 3;
   private const int BASE_BOMB_COUNT = 1;
   private const int BASE_BOMB_PAWER = 1;

   public float _playerSpeed;
   public int _playerBombCount;
   public int _playerBombPawer;
   
   public bool _canInstallBomb;
   
   public CarryState _playerCarryState;
   public LifeState _playerLifeState;

   private void Start() => InitPlayerData();

   private void InitPlayerData()
   {
      _playerCarryState = CarryState.Grounded;
      _playerLifeState = LifeState.Normal;
      
      _playerSpeed = BASE_SPEED;
      _playerBombCount = BASE_BOMB_COUNT;
      _playerBombPawer = BASE_BOMB_PAWER;
   }

   private void Update()
   {
      CheckBombCount();
   }

   private void CheckBombCount()
   {
      if (_playerBombCount <= 0) _canInstallBomb = false;
   }
}
