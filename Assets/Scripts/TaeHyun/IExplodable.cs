using Unity.Netcode;

/// <summary>
/// (임시) 폭탄의 폭발 범위 안에 있을 때 반응하는 물체의 공통 규격. 이름과 매개변수는 팀 확인 전
/// 상자, 폭탄, 플레이어, 아이템이 구현한다. 벽은 폭발을 막기만 하고 반응하지 않으므로 구현하지 않는다
/// </summary>
public interface IExplodable
{
    /// <summary>
    /// 폭발에 맞았을 때 호출. 폭발 한 번에 대상마다 한 번씩, 호스트에서만 호출됨
    /// 상자: 부서지고 아이템 생성 / 폭탄: 즉시 폭발 / 플레이어: 기절 / 아이템: 사라짐
    /// </summary>
    /// <param name="lastHandler">폭탄을 마지막으로 다룬 사람. 처치 점수 구현시 사용</param>
    /// 기록은 폭탄이 갖고, 여기서는 기절 처리에 넘겨주기만 함
    void OnExploded(NetworkObject lastHandler);
}
