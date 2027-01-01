using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 상자 대신 숫자 키 1~4로 각 구역의 아이템을 소환해 보는 테스트용 스크립트. 호스트 창에서만 동작합니다.
/// 전부 테스트 용입니다 추후 삭제하고 실제 게임에서는 상자 폭발 반응에서 
/// ItemSpawner.Instance.SpawnItem을 호출하면 됩니다.
/// </summary>
public class ItemSpawnTester : MonoBehaviour
{
    [Tooltip("숫자 키 1, 2, 3, 4로 소환할 곳. 맵 가운데(ItemSpawner)에서 떨어진 칸 수이며 왼쪽 아래, 오른쪽 아래, 왼쪽 위, 오른쪽 위 순서다")]
    [SerializeField] private Vector2Int[] _testOffsets =
    {
        new Vector2Int(-5, -4),
        new Vector2Int(5, -4),
        new Vector2Int(-5, 4),
        new Vector2Int(5, 4),
    };

    [Tooltip("아이템이 한곳에 겹치지 않도록 위 칸에서 흩어 놓는 칸 수")]
    [SerializeField, Min(0)] private int _scatterCells = 1;

    private void Update()
    {
        NetworkManager network = NetworkManager.Singleton;
        Keyboard keyboard = Keyboard.current;
        if (network == null || !network.IsServer || keyboard == null) return;

        for (int i = 0; i < _testOffsets.Length; i++)
        {
            // Key.Digit1~Digit4는 번호가 이어져 있어, 순서를 더하면 그 칸의 숫자 키가 된다.
            if (keyboard[Key.Digit1 + i].wasPressedThisFrame) SpawnNear(_testOffsets[i]);
        }
    }

    // 맵 가운데에서 offset만큼 떨어진 칸 주변에 소환한다. 무엇이 어느 보따리에서 나왔는지는 ItemSpawner가 콘솔에 남긴다.
    private void SpawnNear(Vector2Int offset)
    {
        // Random.Range(정수)는 끝값을 포함하지 않으므로 1을 더해야 양쪽으로 같은 칸 수만큼 흩어진다.
        int x = offset.x + Random.Range(-_scatterCells, _scatterCells + 1);
        int z = offset.y + Random.Range(-_scatterCells, _scatterCells + 1);

        // 한 칸이 1이므로 떨어진 칸 수를 그대로 더하면 그 칸의 중심이 된다.
        ItemSpawner spawner = ItemSpawner.Instance;
        spawner.SpawnItem(spawner.transform.position + new Vector3(x, 0f, z));
    }
}
