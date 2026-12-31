using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 체인 디버프 아이템. 사용하면 두 플레이어를 사슬로 묶는다.
/// 누구를 묶을지만 정하고, 묶인 뒤의 일(길이 감소, 이동 제한, 시간이 지나면 풀림)은 모두 Chain이 맡는다.
/// 묶은 사슬은 따로 생기는 오브젝트이므로, 사용한 아이템이 바로 사라져도 사슬은 남는다.
/// </summary>
public class ChainItem : ItemBase
{
    // 사슬은 항상 두 명을 묶는다.
    private const int TARGET_COUNT = 2;

    [SerializeField] private Chain _chainPrefab;

    /// <summary>
    /// 대상 두 명을 찾아 사슬로 묶고 성공 여부를 반환. 묶을 사람이 부족하면 false
    /// </summary>
    protected override bool ApplyEffect(NetworkObject user)
    {
        List<NetworkObject> targets = FindTargets(user);
        if (targets.Count < TARGET_COUNT) return false;

        return Chain.TryBind(_chainPrefab, targets[0], targets[1]);
    }

    // 묶을 사람을 찾는다. 지금은 팀 정보가 없어 사용한 사람만 빼고 고르므로, 같은 팀이 묶일 수도 있다.
    // 팀 정보가 생기면 이 함수만 '상대 팀 두 명'을 고르도록 바꾸면 된다.
    private List<NetworkObject> FindTargets(NetworkObject user)
    {
        List<NetworkObject> targets = new List<NetworkObject>();

        // ConnectedClientsList: 호스트가 관리하는 접속자 목록. PlayerObject는 그 사람의 캐릭터이고, 아직 생기지 않았으면 null이다.
        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            NetworkObject player = client.PlayerObject;
            if (player != null && player != user) targets.Add(player);
        }

        // (임시) 두 명만 접속해 시험할 때는 다른 사람이 한 명뿐이므로, 사용한 사람도 함께 묶는다.
        if (targets.Count < TARGET_COUNT) targets.Add(user);

        return targets;
    }
}
