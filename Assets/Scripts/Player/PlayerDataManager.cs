using Unity.Netcode;
using UnityEngine;

public class PlayerDataManager : NetworkBehaviour
{
   public static PlayerDataManager Instance { get; private set; }

   private void Awake()=> SetSingleton();

   public float _basePlayerSpeed;
   public int _baseBombCount;
   // [SerializeField] private int _baseBombPawer;
   
   public CarryState _playerCarryState;
   public LifeState _playerLifeState;

   private void Start() => InitPlayerData();

   private void InitPlayerData()
   {
      _playerCarryState = CarryState.Grounded;
      _playerLifeState = LifeState.Normal;
      
      Debug.Log($"InitPlayerData : 플레이어 상태 {_playerCarryState}/ {_playerLifeState}");
   }

   private void SetSingleton()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(gameObject);
         return;
      }

      Instance = this;
      DontDestroyOnLoad(gameObject);
   }
}
