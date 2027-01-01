using Unity.Netcode;
using UnityEngine;

/// <summary>
/// ItemTest 씬에서 버튼으로 접속하고, 접속한 순서에 맞는 자리에 플레이어를 놓는 테스트용 스크립트.
/// 방 입장 기능 없이도 두 명이 아이템을 시험할 수 있게 한다. 실제 게임에서는 사용하지 않는다.
/// </summary>
public class ItemTestStarter : MonoBehaviour
{
    [Tooltip("플레이어가 생기는 자리. 자리 수만큼만 접속할 수 있다 (0번 = 호스트)")]
    [SerializeField] private Transform[] _spawnPoints;

    [Tooltip("이 씬에서 실행 중에 생기는 네트워크 프리팹 (사슬 등)")]
    [SerializeField] private GameObject[] _networkPrefabs;

    // 콜백은 접속하기 전에 등록되어 있어야 하므로, NetworkManager가 준비된 뒤 가장 먼저 실행되는 Start에서 등록한다.
    private void Start()
    {
        NetworkManager.Singleton.ConnectionApprovalCallback = ApproveConnection;
        RegisterNetworkPrefabs();
    }

    // 실행 중에 생길 프리팹을 접속 전에 등록한다. 등록되어 있어야 호스트가 만든 오브젝트가 참가자 화면에도 생긴다.
    // 팀 공용 목록(DefaultNetworkPrefabs)을 바꾸지 않고도 시험할 수 있도록 이 씬에서만 따로 등록한다.
    private void RegisterNetworkPrefabs()
    {
        NetworkManager network = NetworkManager.Singleton;

        foreach (GameObject prefab in _networkPrefabs)
        {
            // 유니티가 공용 목록에 자동으로 넣었을 수도 있다. 두 번 등록하면 오류가 나므로 없을 때만 넣는다.
            if (!network.NetworkConfig.Prefabs.Contains(prefab)) network.AddNetworkPrefab(prefab);
        }
    }

    // OnGUI: 화면에 간단한 버튼을 바로 그리는 함수. 테스트용이라 UI 오브젝트를 따로 만들지 않는다.
    private void OnGUI()
    {
        // 접속한 뒤에는 버튼이 필요 없다.
        NetworkManager network = NetworkManager.Singleton;
        if (network == null || network.IsListening) return;

        // Button은 버튼을 그리고, 누른 순간에만 true를 돌려준다.
        if (GUI.Button(new Rect(20, 20, 200, 50), "호스트로 시작")) network.StartHost();
        if (GUI.Button(new Rect(20, 80, 200, 50), "참가하기")) network.StartClient();
    }

    // 누군가 접속할 때 호스트에서 호출되는 콜백. response에 채운 값대로 접속을 허용하고 플레이어를 만든다.
    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        // 호스트 자신이 접속할 때는 아직 아무도 없어 0이고, 다음 사람은 1이 되어 서로 다른 자리에 생긴다.
        int index = NetworkManager.Singleton.ConnectedClientsIds.Count;

        response.Approved = index < _spawnPoints.Length;
        if (!response.Approved)
        {
            response.Reason = "자리가 가득 찼습니다";
            return;
        }

        // CreatePlayerObject: NetworkManager에 등록된 플레이어 프리팹을 아래 위치에 만들어 접속한 사람에게 준다.
        response.CreatePlayerObject = true;
        response.Position = _spawnPoints[index].position;
        response.Rotation = _spawnPoints[index].rotation;
    }
}
