using UnityEngine;

/// <summary>
/// 이동 및 폭발의 막기 처리를 위한 임시 클래스
/// 위치 상태와 플레이어의 생존 상태 변경에 따라 호출됨
/// </summary>
public class CellBlocker : MonoBehaviour
{
   [SerializeField] private bool _blockMovement;
   [SerializeField] private bool _blockExplosion;
   public bool BlockMovement {get {return _blockMovement;} }
   public bool BlockExplosion { get { return _blockExplosion;} }
   
   public void SetMovementBlock(bool isBlocked)
   {
      _blockMovement = isBlocked;
   }

   public void SetExplosionBlock(bool isBlocked)
   {
      _blockExplosion =  isBlocked;
   }
}
