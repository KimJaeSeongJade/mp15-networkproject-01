using UnityEngine;

/// <summary>
/// 이동 및 폭발의 막기 처리를 위한 임시 클래스
/// 위치 상태와 플레이어의 생존 상태 변경에 따라 호출됨
/// </summary>
public class CellBlocker : MonoBehaviour
{
   [SerializeField] private bool _blockMovement;
   [SerializeField] private bool _blockExplosion;
   
   [Tooltip("(0, 0)이면 던지기 지형을 탈출할 수 있는 출구가 아니다")]
   [SerializeField] private Vector2Int _exitDirection;
   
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

   // direction (x, y)에서 위로 걸으면 (0, 1)이 된다.
   public bool IsPlayerMoveBlocked(Vector2Int direction)
   {
      if (!_blockMovement) return false; // 이동을 막는 물체인지 여부

      if (_exitDirection == Vector2Int.zero) return true; // 출구인지 여부. ex) 벽, 던지기 전용 지형.
      
      // 예를 들어, 출구가 위로 열려있는데 좌우로 가려고 하면 움직임 막기.
      return direction != _exitDirection; 
   }
}
