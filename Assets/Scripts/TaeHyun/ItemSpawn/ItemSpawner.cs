using Unity.Netcode;
using UnityEngine;
        
/// <summary>
/// 구역마다 보따리를 하나씩 갖고, 요청받은 위치가 속한 구역의 보따리에서 아이템을 꺼내 소환한다.
/// 이 오브젝트가 있는 자리를 기준으로 구역을 나누므로, 씬에 하나만 만들어 맵 가운데에 둔다.
/// 보따리는 호스트만 사용하고 결과인 아이템만 모두에게 보이면 되므로, 이 오브젝트는 네트워크로 공유하지 않는다.
/// </summary>
public class ItemSpawner : MonoBehaviour
{
    // 맵을 가로 둘, 세로 둘로 나누므로 구역은 항상 네 개다.
    private const int ZONE_COLUMNS = 2;
    private const int ZONE_ROWS = 2;

    // 상자마다 인스펙터에서 연결하지 않아도 어디서든 찾을 수 있게 한다.
    public static ItemSpawner Instance { get; private set; }

    [Tooltip("보따리에 넣을 아이템 종류와 개수. 모든 구역이 똑같이 사용한다")]
    [SerializeField] private ItemBagEntry[] _bagContents;

    // 번호가 구역 번호와 같다. 구역마다 따로 두어 한 구역에 좋은 아이템이 몰리지 않게 한다.
    private ItemBag[] _bags;

    private void Awake()
    {
        Instance = this;
        CreateBags();
    }

    /// <summary>
    /// 위치가 속한 구역의 보따리에서 무작위로 하나를 꺼내 그 자리에 소환하고 그 아이템을 반환. 호스트에서만 동작하며 실패하면 null
    /// </summary>
    /// <param name="position">아이템을 놓을 칸의 중심. 좌표가 마이너스여도 된다</param>
    public ItemBase SpawnItem(Vector3 position)
    {
        // 접속자마다 따로 뽑으면 서로 다른 아이템이 나오므로 호스트만 뽑는다.
        if (!NetworkManager.Singleton.IsServer) return null;

        // 두 위치를 빼면 맵 가운데에서 어느 쪽으로 얼마나 떨어졌는지가 나온다.
        int zone = GetZone(position - transform.position);
        ItemBase prefab = _bags[zone].Draw();
        if (prefab == null)
        {
            Debug.LogError("ItemSpawner: 보따리에 넣을 아이템이 인스펙터에서 설정되지 않았습니다");
            return null;
        }

        ItemBase item = CreateItem(prefab, position);

        // 두 번째 값으로 item을 넘기면, 콘솔에서 이 로그를 눌렀을 때 Hierarchy의 그 아이템이 표시된다.
        Debug.Log($"ItemSpawner: {zone}번 보따리에서 {prefab.name} 소환, 위치 {position}", item);
        return item;
    }

    // 맵 가운데에서 떨어진 방향으로 구역 번호를 구한다. 0: 왼쪽 아래, 1: 오른쪽 아래, 2: 왼쪽 위, 3: 오른쪽 위
    // 칸 번호 대신 방향만 보므로 Grid의 위치나 맵 크기와 상관없이 항상 0~3 중 하나가 나온다.
    private static int GetZone(Vector3 fromCenter)
    {
        // 가운데보다 왼쪽(x)이나 아래쪽(z)이면 마이너스가 된다. 정확히 가운데 줄이면 0이라 오른쪽과 위쪽에 들어간다.
        int column = fromCenter.x < 0f ? 0 : 1;
        int row = fromCenter.z < 0f ? 0 : 1;

        // 위쪽 줄이면 아래쪽 줄의 구역 수(2)만큼 건너뛰어 0~3이 겹치지 않게 한다.
        return row * ZONE_COLUMNS + column;
    }

    // 구역 수만큼 보따리를 만든다. 내용은 같지만 남은 개수는 보따리마다 따로 센다.
    private void CreateBags()
    {
        _bags = new ItemBag[ZONE_COLUMNS * ZONE_ROWS];
        for (int i = 0; i < _bags.Length; i++) _bags[i] = new ItemBag(_bagContents);
    }

    // 프리팹으로 아이템을 만들어 모든 접속자에게 보이게 한다.
    private ItemBase CreateItem(ItemBase prefab, Vector3 position)
    {
        ItemBase item = Instantiate(prefab, position, Quaternion.identity);

        // Spawn: 호스트에서 만든 오브젝트를 모든 접속자에게도 생기게 한다. true는 씬이 바뀌면 함께 사라지게 하는 옵션이다.
        item.NetworkObject.Spawn(true);
        return item;
    }
}
