using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
   public static PlayerDataManager Instance { get; private set; }

   private void Awake()
   {
      SetSingleton();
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
