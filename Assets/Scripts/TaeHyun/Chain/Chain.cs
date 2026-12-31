using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 두 플레이어를 묶고, 시간이 지날수록 짧아지다가 시간이 다 되면 풀리는 사슬.
/// 묶을 때마다 프리팹에서 하나씩 생기고 풀리면 사라지므로, 두 팀이 동시에 써도 서로 섞이지 않는다.
/// 사용법: 체인 아이템의 사용 처리(호스트)에서 Chain.TryBind(사슬 프리팹, 적1, 적2)를 호출한다.
/// </summary>
[RequireComponent(typeof(ChainView))]
public class Chain : NetworkBehaviour
{
    [Tooltip("처음 묶였을 때의 길이 (칸)")]
    [SerializeField, Min(1f)] private float _startLength = 10f;

    [Tooltip("다 줄어들었을 때의 길이 (칸)")]
    [SerializeField, Min(1f)] private float _minLength = 2f;

    [Tooltip("묶여 있는 시간 (초). 이 시간 동안 최소 길이까지 줄어들고, 끝나면 풀린다")]
    [SerializeField, Min(0.1f)] private float _shrinkDuration = 10f;

    [Tooltip("사슬 끝에서 이 거리 안에 들어오면 느려지기 시작 (칸)")]
    [SerializeField, Min(0.01f)] private float _slowRange = 3f;

    [Tooltip("사슬 끝에서의 속도 비율 (1 = 원래 속도)")]
    [SerializeField, Range(0.05f, 1f)] private float _minSpeedRatio = 0.3f;

    // NetworkVariable: 서버가 값을 바꾸면 모든 접속자에게 복제되는 변수. 쓰기는 기본값인 서버 전용이다.
    private readonly NetworkVariable<ChainState> _state = new NetworkVariable<ChainState>();

    private ChainView _view;
    private ChainTether _firstPlayer;
    private ChainTether _secondPlayer;
    private bool _isAttached;

    public float SlowRange => _slowRange;
    public float MinSpeedRatio => _minSpeedRatio;

    // ServerTime: 모든 PC가 서버에 맞춰 계산하는 공통 시각. 각자의 Time.time은 켠 시점이 달라 비교할 수 없다.
    private float ElapsedTime => (float)(NetworkManager.ServerTime.Time - _state.Value.StartTime);

    // 묶인 시각과 현재 시각만으로 지금 길이를 구하므로, 길이를 계속 전송하지 않아도 모든 PC에서 거의 같은 값이 된다.
    public float CurrentLength
    {
        get
        {
            // 지난 시간을 전체 시간으로 나눈 진행률이다. Lerp는 진행률을 0~1로 제한하므로 최소 길이보다 짧아지지 않는다.
            float progress = ElapsedTime / _state.Value.Duration;
            return Mathf.Lerp(_startLength, _minLength, progress);
        }
    }

    /// <summary>
    /// 두 플레이어를 새 사슬로 묶고 성공 여부를 반환. 호스트에서만 성공
    /// 이미 다른 사슬에 묶여 있으면 그 사슬을 풀고 처음 길이부터 다시 묶는다
    /// </summary>
    public static bool TryBind(Chain chainPrefab, NetworkObject first, NetworkObject second)
    {
        if (!CanBind(first, second)) return false;

        GetOrAddTether(first).Release();
        GetOrAddTether(second).Release();

        // Spawn: 서버에서 만든 오브젝트를 모든 접속자에게도 생기게 한다. true는 씬이 바뀌면 함께 사라지게 하는 옵션이다.
        Chain chain = Instantiate(chainPrefab);
        chain.NetworkObject.Spawn(true);
        chain.Begin(first, second);
        return true;
    }

    /// <summary>
    /// 시간이 끝나기 전에 사슬을 푼다. 호스트에서만 동작
    /// </summary>
    public void Release()
    {
        // Despawn: 모든 접속자에게서 오브젝트를 없앤다. 이때 각 PC에서 OnNetworkDespawn이 실행되어 이동 제한도 함께 풀린다.
        if (IsServer && IsSpawned) NetworkObject.Despawn();
    }

    private void Awake()
    {
        _view = GetComponent<ChainView>();
    }

    public override void OnNetworkDespawn()
    {
        DetachPlayers();
    }

    private void Update()
    {
        if (!IsSpawned || !_state.Value.IsBound) return;

        // 사슬 정보가 플레이어보다 먼저 도착할 수 있으므로, 두 플레이어를 찾을 때까지 매 프레임 다시 시도한다.
        if (!_isAttached) TryAttachPlayers();

        if (IsServer && ShouldRelease()) Release();
    }

    // 묶을 수 있는 두 사람인지 확인한다. 대상을 못 찾았거나 같은 사람을 두 번 골랐으면 묶을 수 없다.
    private static bool CanBind(NetworkObject first, NetworkObject second)
    {
        if (first == null || second == null || first == second) return false;

        return first.IsSpawned && second.IsSpawned && first.NetworkManager.IsServer;
    }

    // 플레이어의 ChainTether를 찾고, 없으면 붙인다. 덕분에 플레이어 프리팹을 고치지 않아도 묶을 수 있다.
    // 각 PC가 자기 화면의 플레이어에게 따로 붙인다. 네트워크 컴포넌트가 아니라서 실행 중에 붙여도 PC끼리 어긋나지 않는다.
    private static ChainTether GetOrAddTether(NetworkObject player)
    {
        // TryGetComponent: 컴포넌트가 있으면 true와 함께 out 변수에 담아 준다.
        if (player.TryGetComponent(out ChainTether tether)) return tether;

        return player.gameObject.AddComponent<ChainTether>();
    }

    // 묶인 두 사람과 시작 시각을 기록해 모두에게 공유하고, 서버에서는 바로 연결한다.
    private void Begin(NetworkObject first, NetworkObject second)
    {
        _state.Value = new ChainState
        {
            FirstPlayerId = first.NetworkObjectId,
            SecondPlayerId = second.NetworkObjectId,
            StartTime = NetworkManager.ServerTime.Time,
            Duration = _shrinkDuration
        };

        TryAttachPlayers();
    }

    // 공유받은 번호로 두 플레이어를 찾아 서로 묶는다. 한 명이라도 없으면 아무것도 하지 않는다.
    private void TryAttachPlayers()
    {
        _firstPlayer = FindPlayer(_state.Value.FirstPlayerId);
        _secondPlayer = FindPlayer(_state.Value.SecondPlayerId);
        if (_firstPlayer == null || _secondPlayer == null) return;

        _firstPlayer.Attach(this, _secondPlayer);
        _secondPlayer.Attach(this, _firstPlayer);
        _view.Show(_firstPlayer.transform, _secondPlayer.transform);
        _isAttached = true;
    }

    private void DetachPlayers()
    {
        // 접속을 끊은 플레이어는 이미 파괴되어 null일 수 있다.
        if (_firstPlayer != null) _firstPlayer.Detach(this);
        if (_secondPlayer != null) _secondPlayer.Detach(this);
    }

    // 네트워크 번호에 해당하는 플레이어를 찾는다. 아직 스폰되지 않았거나 나갔으면 null을 돌려준다.
    private ChainTether FindPlayer(ulong networkObjectId)
    {
        // SpawnedObjects: 이 PC에 스폰된 네트워크 오브젝트를 번호로 찾는 목록.
        bool isFound = NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(networkObjectId, out NetworkObject player);
        return isFound ? GetOrAddTether(player) : null;
    }

    // 시간이 다 됐거나 한 명이 나갔으면 풀어야 한다.
    // 기절은 해제 조건이 아니다. 묶인 사람이 기절해도 시간이 끝날 때까지 사슬은 유지된다.
    private bool ShouldRelease()
    {
        return ElapsedTime >= _state.Value.Duration || _firstPlayer == null || _secondPlayer == null;
    }
}
