using Unity.Netcode;

/// <summary>
/// 이동 속도 증가 아이템. 사용한 사람의 이동 속도를 올린다.
/// (임시) 지금은 종류만 구분하는 껍데기이고, 효과는 아직 없다
/// </summary>
public class MoveSpeedItem : ItemBase
{
    /// <summary>
    /// (임시) 아직 적용할 효과가 없어 항상 false. 그래서 사용해도 쓰지 않은 것으로 처리된다
    /// </summary>
    protected override bool ApplyEffect(NetworkObject user)
    {
        return false;
    }
}
