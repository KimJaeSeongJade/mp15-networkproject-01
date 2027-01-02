using Unity.Netcode;
using UnityEngine;

public class PlayerData : NetworkBehaviour
{
   [SerializeField] private PlayerLife _playerLife;
   [SerializeField] private Carriable _carryState;
   [SerializeField] private PlayerHand _playerHand;
   
   // 기본 능력치
   private const float BASE_SPEED = 3;
   private const int BASE_BOMB_COUNT = 1;
   private const int BASE_BOMB_PAWER = 1;

   // 플레이어 현재 능력치
   public float _playerSpeed;
   public int _playerBombCount;
   public int _playerBombPawer;
   
   // 플레이어 기능 체크
   public bool _canPlayerInstall;
   public bool _haveGloves;
   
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
      if(!IsOwner) return;
      // 설치 폭탄 수량 확인 / 생존 상태 / 위치 상태 / 빈손인지 체크함.
      if (_playerBombCount > 0 && _playerLife.State == LifeState.Normal && _carryState.State == CarryState.Grounded && _playerHand.IsEmpty)
      {
         _canPlayerInstall = true;
      }
      else
      {
         _canPlayerInstall = false;
      }
   }
}
