using UnityEngine;

public class GridTest : MonoBehaviour
{
    private Vector2Int _lastCell = new Vector2Int(-999, 999); // (0, 0)은 있는 칸이므로 존재 불가 칸 입력

    private void Update()
    {
        Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);

        // 칸이 바뀔 때만 출력
        if (cell == _lastCell)
        {
            return;
        }
        
        GridManager.Instance.RemoveCell(gameObject, _lastCell);
        GridManager.Instance.AddCell(gameObject, cell);

        Debug.Log($"이전 칸 {GridManager.Instance.GetContainedObject(_lastCell).Count}개 " +
                  $"/ 새 칸 {GridManager.Instance.GetContainedObject(cell).Count}개");

        Debug.Log($"이전 칸 이동 막힘 {GridManager.Instance.IsMoveBlocked(_lastCell)}, " +
                  $"폭발 막힘 {GridManager.Instance.IsExplodeBlocked(_lastCell)} " +
                  $"/ 새 칸 이동 막힘 {GridManager.Instance.IsMoveBlocked(cell)}, " +
                  $"폭발 막힘 {GridManager.Instance.IsExplodeBlocked(cell)}");

        _lastCell = cell;
        
        Vector3 center = GridManager.Instance.CellToWorld(cell);
        bool isInMap = GridManager.Instance.IsCellInMap(cell);
        
        Debug.Log($"칸 {cell} / 중심 {center} / 맵 안 {isInMap}");
    }
}
