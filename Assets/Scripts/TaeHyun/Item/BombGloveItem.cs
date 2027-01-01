using Unity.Netcode;

/// <summary>
/// 폭탄 처리 장갑 아이템. 사용한 사람이 폭탄을 들고 던질 수 있게 한다.
/// (임시) 지금은 종류만 구분하는 껍데기이고, 효과는 아직 없다
/// </summary>
public class BombGloveItem : ItemBase
{
    /// <summary>
    /// (임시) 아직 적용할 효과가 없어 항상 false. 그래서 사용해도 쓰지 않은 것으로 처리된다
    /// </summary>
    protected override bool ApplyEffect(NetworkObject user)
    {
        return false;
    }
}
