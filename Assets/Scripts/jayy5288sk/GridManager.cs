using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Grid))]
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; } // 싱글톤. 어디서든 GridManager를 찾을 수 있도록 해줌. 
    
    [SerializeField] private Vector2Int _mapSize = new Vector2Int(15, 13); // 맵 크기(가로 칸, 세로 칸)
    
    private Grid _grid; // 좌표 변환용 Grid 컴포넌트
    private readonly Dictionary<Vector2Int, List<GameObject>> _cells = new(); // 칸에 놓인 오브젝트 목록

    private void Awake() => Init();

    // 월드 좌표를 칸 번호로 변환
    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3Int position = _grid.WorldToCell(worldPosition);
        
        return new Vector2Int(position.x, position.y);
    }

    // 칸 번호를 월드 좌표로 변환
    public Vector3 CellToWorld(Vector2Int cellPosition)
    {
        Vector3 position = _grid.GetCellCenterWorld(new Vector3Int(cellPosition.x, cellPosition.y, 0));
        position.y = 0f;
        return position;
    }
    
    // 칸 번호가 맵 안에 있는지 판별
    public bool IsCellInMap(Vector2Int cell)
    {
        return cell.x >= 0 
               && cell.x < _mapSize.x
               && cell.y >=0
               && cell.y < _mapSize.y;
    }
    
    private void Init()
    {
        Instance = this;
        _grid = GetComponent<Grid>();
    }
}