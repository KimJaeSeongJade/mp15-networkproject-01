using System;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 사슬에 묶인 플레이어 쪽 연결부. 묶일 때 Chain이 플레이어에게 자동으로 붙이므로 프리팹에 미리 붙이지 않아도 된다.
/// 이동 스크립트는 그대로 두고, 이동이 끝난 뒤 사슬 길이를 넘은 만큼만 위치를 되돌린다. 자기 캐릭터(주인 PC)에서만 동작한다.
/// 칸 단위 이동은 칸 사이에서 위치가 바뀌면 안 되므로, SetDestinationSource를 등록하고 CanMove와 GetSpeedRatio를 직접 물어본다.
/// </summary>
// DefaultExecutionOrder: 숫자가 작을수록 먼저 실행된다. ChainView가 사슬을 그리기 전에 위치를 먼저 확정하기 위해 앞당긴다.
[DefaultExecutionOrder(-10)]
public class ChainTether : MonoBehaviour
{
    // 거리 계산에서 생기는 아주 작은 오차 때문에 사슬 끝의 칸이 막히지 않도록 두는 여유값이다.
    private const float DISTANCE_TOLERANCE = 0.001f;

    private NetworkObject _networkObject;

    // 묶이지 않은 상태에서는 둘 다 null이다.
    private Chain _chain;
    private ChainTether _partner;

    // 지난 프레임이 끝났을 때의 위치. 이번 프레임에 얼마나 움직였는지 구할 때 쓴다.
    private Vector3 _previousPosition;

    // Func<Vector3>: 호출하면 Vector3를 돌려주는 함수를 담는 변수. 이동 스크립트의 종류를 몰라도 도착할 위치를 물어볼 수 있다.
    private Func<Vector3> _destinationSource;

    // 상대가 접속을 끊으면 사슬이 풀리기 전 잠깐 _partner만 null이 될 수 있어 함께 확인한다.
    public bool IsBound => _chain != null && _partner != null;

    // 이 플레이어가 도착할 위치. 알려준 함수가 없으면 현재 위치를 쓴다.
    private Vector3 Destination => _destinationSource != null ? _destinationSource() : transform.position;

    private void Awake()
    {
        _networkObject = GetComponent<NetworkObject>();
    }

    // LateUpdate는 모든 Update가 끝난 뒤 실행되므로, 이동 스크립트가 이번 프레임에 옮긴 결과를 보고 고칠 수 있다.
    private void LateUpdate()
    {
        // 위치는 주인만 바꿀 수 있고, 칸 단위 이동은 스스로 제한을 지키므로 건드리지 않는다.
        if (!IsBound || !_networkObject.IsOwner || _destinationSource != null) return;

        // 움직이지 않았으면 그대로 둔다. 사슬이 짧아졌다는 이유로 가만히 있는 사람을 끌어당기지 않는다.
        if (GetFlatOffset(_previousPosition, transform.position) != Vector3.zero)
            transform.position = LimitMove(_previousPosition, transform.position);

        _previousPosition = transform.position;
    }

    /// <summary>
    /// (칸 단위 이동 전용) 도착할 칸의 월드 위치를 알려주는 함수를 등록한다. 모든 PC에서 등록해야 한다
    /// 둘이 동시에 반대로 출발해도 사슬 길이를 넘지 않게 되고, 위치를 직접 되돌리는 처리는 꺼진다
    /// </summary>
    public void SetDestinationSource(Func<Vector3> destinationSource)
    {
        _destinationSource = destinationSource;
    }

    /// <summary>
    /// from에서 to로 이동해도 되는지 확인. 높이는 무시한다. 묶여 있지 않으면 항상 true
    /// </summary>
    public bool CanMove(Vector3 from, Vector3 to)
    {
        if (!IsBound) return true;

        // 이미 사슬 길이보다 멀리 있더라도 가까워지는 이동은 허용해야 제자리에 갇히지 않는다.
        float nextDistance = GetPartnerDistance(to);
        return nextDistance <= _chain.CurrentLength + DISTANCE_TOLERANCE || nextDistance < GetPartnerDistance(from);
    }

    /// <summary>
    /// 현재 위치에서 direction(길이 1)으로 움직일 때의 속도 비율 (1 = 원래 속도). 묶여 있지 않으면 항상 1
    /// </summary>
    public float GetSpeedRatio(Vector3 position, Vector3 direction)
    {
        if (!IsBound) return 1f;

        // 속도는 화면에 보이는 거리에 맞춰 자연스럽게 변해야 하므로, 도착할 위치가 아닌 상대의 현재 위치를 사용한다.
        Vector3 offset = GetFlatOffset(_partner.transform.position, position);

        // Dot(내적)은 두 방향이 얼마나 같은 쪽인지를 -1~1로 알려준다.
        // 1이면 상대에게서 곧장 멀어지는 중, 0이면 옆으로 이동, 음수면 가까워지는 중이다.
        float outwardAmount = Vector3.Dot(direction, offset.normalized);
        if (outwardAmount <= 0f) return 1f;

        // InverseLerp는 느려지기 시작하는 지점에서 1, 사슬 끝에서 0을 돌려준다.
        // 이 값을 Lerp로 MinSpeedRatio~1 범위로 바꾼다. 비율이 0이 되면 마지막 칸에 도착하지 못하므로 하한을 둔다.
        float length = _chain.CurrentLength;
        float remaining = Mathf.InverseLerp(length, length - _chain.SlowRange, offset.magnitude);
        float slowRatio = Mathf.Lerp(_chain.MinSpeedRatio, 1f, remaining);

        // 곧장 멀어질수록 slowRatio를 많이, 옆으로 움직일수록 조금만 반영해 속도가 갑자기 바뀌지 않게 한다.
        return Mathf.Lerp(1f, slowRatio, outwardAmount);
    }

    /// <summary>
    /// 이 플레이어가 묶인 사슬을 푼다. 시간이 끝나기 전에 풀어야 할 때 호스트에서 호출
    /// </summary>
    public void Release()
    {
        if (_chain != null) _chain.Release();
    }

    // 사슬로 상대와 묶는다. Chain이 두 플레이어에게 한 번씩 호출한다.
    public void Attach(Chain chain, ChainTether partner)
    {
        _chain = chain;
        _partner = partner;

        // 묶이기 전에 움직인 거리까지 이번 이동으로 계산하지 않도록, 묶인 순간의 위치에서 시작한다.
        _previousPosition = transform.position;
    }

    // 사슬을 풀어 제한 없이 움직이게 한다.
    public void Detach(Chain chain)
    {
        // 그사이 새 사슬에 묶였다면, 늦게 사라지는 이전 사슬이 새 연결까지 끊지 않게 한다.
        if (_chain != chain) return;

        _chain = null;
        _partner = null;
    }

    // from에서 to로 움직인 결과에 사슬을 적용한 위치를 구한다. 사슬 끝에서는 느려지고, 길이를 넘은 만큼은 안쪽으로 되돌아온다.
    private Vector3 LimitMove(Vector3 from, Vector3 to)
    {
        Vector3 movement = GetFlatOffset(from, to);
        movement *= GetSpeedRatio(from, movement.normalized);

        // 이미 길이보다 멀리 있으면 지금 거리까지만 허용한다. 더 멀어지지는 못하지만 갑자기 끌려가지도 않는다.
        Vector3 partnerPosition = _partner.transform.position;
        Vector3 offset = GetFlatOffset(partnerPosition, from);
        float maxDistance = Mathf.Max(_chain.CurrentLength, offset.magnitude);

        // ClampMagnitude는 방향은 그대로 두고 길이만 maxDistance 이하로 줄인다.
        // 이동을 통째로 막지 않고 넘은 만큼만 줄이므로, 사슬 끝에서 옆으로 가면 상대를 중심으로 원을 그리며 돈다.
        offset = Vector3.ClampMagnitude(offset + movement, maxDistance);

        // 높이는 사슬과 상관없으므로 이동 스크립트가 정한 값을 그대로 쓴다.
        return new Vector3(partnerPosition.x + offset.x, to.y, partnerPosition.z + offset.z);
    }

    // position에서 상대가 도착할 위치까지의 거리를 구한다.
    // 상대의 현재 위치로 재면 둘이 동시에 반대로 출발했을 때 사슬 길이를 넘게 된다.
    private float GetPartnerDistance(Vector3 position)
    {
        return GetFlatOffset(_partner.Destination, position).magnitude;
    }

    // 높이는 사슬 길이에 넣지 않으므로 바닥 위(XZ)에서의 차이만 구한다.
    private static Vector3 GetFlatOffset(Vector3 from, Vector3 to)
    {
        return new Vector3(to.x - from.x, 0f, to.z - from.z);
    }
}
