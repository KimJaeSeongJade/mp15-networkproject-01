using UnityEngine;

/// <summary>
/// 벽, 던지기 전용 지형 및 출구는 게임 중에 불변하는 오브젝트이므로 등록 필요. 네트워크가 불필요함.
/// </summary>
[RequireComponent(typeof(CellBlocker))]
public class StaticMapObject : MonoBehaviour
{
    private void Start() => RegisterStaticCells(); // Awake에서 만들어진 이후에 Start가 순서이므로 배치
    
    // 불변 오브젝트 등록
    private void RegisterStaticCells()
    {
        // Scene에 GridManager가 없으면 return
        if (GridManager.Instance == null) return;
        
        Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);
        GridManager.Instance.AddCell(gameObject, cell);
    }
}
