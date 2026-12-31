using System;
using Unity.Netcode;

/// <summary>
/// 사슬 하나의 정보(묶인 두 사람, 시작 시각, 지속 시간).
/// 따로 공유하면 일부만 먼저 도착해 잘못된 조합이 될 수 있으므로, 구조체로 묶어 항상 함께 전송한다.
/// 현재 길이는 이 값들로 각자 계산할 수 있어 공유하지 않는다.
/// </summary>
// INetworkSerializeByMemcpy: 숫자처럼 단순한 값만 있어 메모리 그대로 복사해 전송해도 된다는 표시.
// IEquatable: NetworkVariable이 값이 실제로 바뀌었는지 비교할 때 사용한다.
public struct ChainState : INetworkSerializeByMemcpy, IEquatable<ChainState>
{
    // NetworkObjectId: 네트워크 오브젝트마다 붙는 번호로, 모든 PC에서 같은 플레이어를 가리킨다.
    public ulong FirstPlayerId;
    public ulong SecondPlayerId;

    // 묶인 시각(서버 시각)과 묶여 있는 시간(초)
    public double StartTime;
    public float Duration;

    // 사슬이 막 생겨 정보가 아직 도착하지 않았으면 모든 값이 0인 기본값이라 false다.
    public bool IsBound => Duration > 0f;

    public bool Equals(ChainState other)
    {
        return FirstPlayerId == other.FirstPlayerId
            && SecondPlayerId == other.SecondPlayerId
            && StartTime == other.StartTime
            && Duration == other.Duration;
    }
}
