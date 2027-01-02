using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10)]
[RequireComponent(typeof(Grid))]
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; } // 싱글톤. 어디서든 GridManager를 찾을 수 있도록 해줌. 
    
    [SerializeField] private Vector2Int _mapSize = new Vector2Int(15, 13); // 맵 크기(가로 칸, 세로 칸)
    
    public Vector2Int MapSize => _mapSize; // 외부에서 맵 크기를 읽을 때 사용
    
    private Grid _grid; // 좌표 변환용 Grid 컴포넌트
    private readonly Dictionary<Vector2Int, List<GameObject>> _cells = new(); // 칸에 놓인 오브젝트 목록
    
    private void Awake() => Init();

    // Scene 전환 시, static인 GridManager Instance를 비우기 위함.
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    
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
    public bool  IsCellInMap(Vector2Int cell)
    {
        return cell.x >= 0 
               && cell.x < _mapSize.x
               && cell.y >=0
               && cell.y < _mapSize.y;
    }

    // 해당 칸에 오브젝트 등록. ex) 상자 스폰, 플레이어 칸 진입 
    public void AddCell(GameObject target, Vector2Int eachCell)
    {
        // 칸 Dictionary에 없으면 새로 만들기
        if (!_cells.TryGetValue(eachCell, out List<GameObject> listObjects))
        {
            listObjects = new List<GameObject>();
            _cells.Add(eachCell, listObjects);
        }
        
        // 같은 오브젝트가 두 번 등록이 안되도록 하기
        if (!listObjects.Contains(target))
        {
            listObjects.Add(target);
        }
    }

    // 해당 칸의 오브젝트 제거 ex) 상자 부술 때, 플레이어 칸 이탈
    public void RemoveCell(GameObject target, Vector2Int eachCell)
    {
        // 해당 칸 Dictionary에 오브젝트가 있으면 제거
        if (_cells.TryGetValue(eachCell, out List<GameObject> listObjects))
        {
            listObjects.Remove(target);
        }
    }

    // 해당 칸에 오브젝트가 있는지 읽어 오기(읽기 전용). ex) 폭발에 맞는 대상을 찾기 용도
    public IReadOnlyList<GameObject> GetContainedObject(Vector2Int cell)
    {
        if (_cells.TryGetValue(cell, out List<GameObject> listObjects))
        {
            return listObjects;
        }
        
        return Array.Empty<GameObject>(); // 없으면 빈 목록 제시
    }

    // 움직임이 블록되는지 판별
    public bool IsMoveBlocked(Vector2Int targetCell)
    {
        if (!IsCellInMap(targetCell)) return true;

        foreach (GameObject objects in GetContainedObject(targetCell))
        {
            if (objects != null
                && objects.TryGetComponent(out CellBlocker blocker)
                && blocker.BlockMovement)
            {
                return true;
            }
        }

        return false;
    }
    
    // 폭발이 블록되는지 판별
    public bool IsExplodeBlocked(Vector2Int targetCell)
    {
        if (!IsCellInMap(targetCell)) return true;

        foreach (GameObject objects in GetContainedObject(targetCell))
        {
            if (objects != null
                && objects.TryGetComponent(out CellBlocker blocker)
                && blocker.BlockExplosion)
            {
                return true;
            }
        }
        
        return false;
    }
    
    // 걸어서 인접한 칸을 갈 수 있는지 판별
    public bool IsCanPlayerMove(Vector2Int currentCell, Vector2Int targetCell)
    {
        if (!IsCellInMap(targetCell)) return false; // 맵 안에 없으면 이동 불가
        
        Vector2Int direction = targetCell - currentCell;

        foreach (GameObject objects in  GetContainedObject(targetCell))
        {
            if (objects != null
                && objects.TryGetComponent(out CellBlocker blocker)
                && blocker.IsPlayerMoveBlocked(direction))
            {
                return false;
            }
        }
        
        return true;
    }
    
    // 빨강: 이동과 폭발 모두 막음, 파랑: 이동만 막음, 초록: 이동 가능
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || _grid == null) return;

        for (int x = 0; x < _mapSize.x; x++)
        {
            for (int y = 0; y < _mapSize.y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);

                if (!IsMoveBlocked(cell)) Gizmos.color = Color.green;
                else if (IsExplodeBlocked(cell)) Gizmos.color = Color.red;
                else Gizmos.color = Color.blue;

                Gizmos.DrawWireCube(CellToWorld(cell), new Vector3(0.9f, 0.05f, 0.9f));
            }
        }
    }
    
    private void Init()
    {
        // 이미  GridManager가 있으면, 나중에 만들어진 것을 제거
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        
        Instance = this;
        _grid = GetComponent<Grid>();
    }
}