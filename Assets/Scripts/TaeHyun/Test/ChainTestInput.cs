using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// C를 누르면 사슬 아이템을 들고 있다가 쓴 것처럼 사용하는 테스트용 스크립트. 테스트 플레이어(ItemTestPlayer)에 붙인다.
/// 시작할 때는 묶지 않고, 이미 묶인 상태에서 다시 누르면 처음 길이부터 새로 묶는다. 아이템을 들고 쓰는 기능이 생기면 필요 없어진다.
/// 나중에 체인 아이템을 들고 쓰는 기능이 생기면, 이 스크립트는 테스트용으로만 남기고 실제 게임에서는 제거한다.
/// </summary>
public class ChainTestInput : NetworkBehaviour
{
    [SerializeField] private ChainItem _itemPrefab;

    private void Update()
    {
        // 한 PC에 두 명의 캐릭터가 모두 있으므로, 자기 캐릭터(IsOwner)만 키를 읽어야 한 번 눌렀을 때 요청도 한 번만 간다.
        if (!IsSpawned || !IsOwner) return;

        // 스페이스는 폭탄 설치 키라서 겹치지 않게 C를 쓴다.
        // wasPressedThisFrame은 누른 순간의 한 프레임만 true라서, 누르고 있어도 한 번만 요청한다.
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.cKey.wasPressedThisFrame) RequestUseItemRpc();
    }

    // SendTo.Server: 누가 누르든 실제 실행은 호스트에서 일어나는 원격 호출. 아이템 사용은 호스트만 할 수 있어 이렇게 요청한다.
    [Rpc(SendTo.Server)]
    private void RequestUseItemRpc()
    {
        // Use는 스폰된 아이템만 사용할 수 있으므로 먼저 모든 접속자에게 생기게 한다.
        ChainItem item = Instantiate(_itemPrefab, transform.position, Quaternion.identity);
        item.NetworkObject.Spawn(true);

        // 실제 게임과 같은 순서로, 효과를 먼저 적용한 다음 아이템을 없앤다. 여기서 NetworkObject는 C를 누른 사람이다.
        // 테스트에서는 누를 때마다 새로 만들기 때문에, 묶을 상대가 없어 실패했어도 남기지 않고 없앤다.
        item.Use(NetworkObject);
        item.NetworkObject.Despawn();
    }
}
