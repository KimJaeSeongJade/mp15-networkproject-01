using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Grid))]
public class GridManager : MonoBehaviour
{
    public static GridManager instance { get; private set; } // 싱글톤. 어디서든 GridManager를 찾을 수 있도록 해줌. 
    
    [SerializeField] private Vector2Int _mapSize = new Vector2Int(15, 13); // 맵 크기(가로 칸, 세로 칸)
    
    private Grid _grid; // 좌표 변환용 Grid 컴포넌트
    private readonly Dictionary<Vector2Int, List<GameObject>> _cells = new(); // 칸에 놓인 오브젝트 목록
    
}