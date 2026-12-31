using Unity.Netcode;
using UnityEngine;

public class PlayerData : NetworkBehaviour
{
   [SerializeField] private PlayerLife PlayerLife;
   
   // 기본 능력치
   private const float BASE_SPEED = 3;
   private const int BASE_BOMB_COUNT = 1;
   private const int BASE_BOMB_PAWER = 1;

   // 플레이어 현재 능력치
   public float _playerSpeed;
   public int _playerBombCount;
   public int _playerBombPawer;
   
   public bool _canPlayerInstall;

   // F는 비어있음 T는 들고있음.
   public bool _isHandFull;
   
   private void Start() => InitPlayerData();

   private void InitPlayerData()
   {
      _playerSpeed = BASE_SPEED;
      _playerBombCount = BASE_BOMB_COUNT;
      _playerBombPawer = BASE_BOMB_PAWER;
   }

   private void Update()
   {
      CheckPlayerInstall();
   }

   private void CheckPlayerInstall()
   {
      // 설치 폭탄 수량 확인 / 생존 상태 / 위치 상태 / 빈손인지 체크함.
      /*if (_playerBombCount > 0 && PlayerLife.LifeState == LifeState.Normal && _playerCarryState == CarryState.Grounded && !_isHandFull)
      {
         _canPlayerInstall = true;
      }
      else
      {
         _canPlayerInstall = false;
      }*/
      if (_playerBombCount > 0 && PlayerLife.LifeState == LifeState.Normal && !_isHandFull)
      {
         _canPlayerInstall = true;
      }
      else
      {
         _canPlayerInstall = false;
      }
   }
}
