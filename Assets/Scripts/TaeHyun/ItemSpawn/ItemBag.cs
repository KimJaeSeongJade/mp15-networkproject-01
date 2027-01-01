using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 아이템 보따리(셔플 백). 정해 둔 종류와 개수를 채워 두고 무작위로 하나씩 꺼내며, 다 꺼내면 새로 채운다.
/// 무엇이 나올지만 정하고 실제로 만드는 일은 하지 않는다. 만드는 일은 ItemSpawner가 맡는다.
/// </summary>
public class ItemBag
{
    // IReadOnlyList: 배열이나 리스트를 읽기만 할 수 있게 받는 형태. 여러 보따리가 같은 목록을 함께 쓰므로 바꾸지 못하게 한다.
    private readonly IReadOnlyList<ItemBagEntry> _contents;

    // 아직 꺼내지 않은 아이템. 같은 종류가 2개면 두 번 들어 있다.
    private readonly List<ItemBase> _remaining = new List<ItemBase>();

    public ItemBag(IReadOnlyList<ItemBagEntry> contents)
    {
        _contents = contents;
    }

    /// <summary>
    /// 무작위로 하나를 꺼내 그 아이템의 프리팹을 반환. 넣어 둔 아이템이 하나도 없으면 null
    /// </summary>
    public ItemBase Draw()
    {
        if (_remaining.Count == 0) Refill();

        // 새로 채웠는데도 비어 있으면 인스펙터에서 내용을 정하지 않은 것이다.
        if (_remaining.Count == 0) return null;

        // Random.Range(정수)는 끝값을 포함하지 않으므로 0부터 마지막 번호까지 같은 확률로 나온다.
        int index = Random.Range(0, _remaining.Count);
        ItemBase prefab = _remaining[index];

        // 꺼낸 것은 빼야 같은 것이 정해 둔 개수보다 많이 나오지 않는다.
        _remaining.RemoveAt(index);
        return prefab;
    }

    // 정해 둔 종류를 개수만큼 다시 넣는다. 프리팹이 비어 있는 칸은 건너뛴다.
    private void Refill()
    {
        foreach (ItemBagEntry entry in _contents)
        {
            if (entry.Prefab == null) continue;

            for (int i = 0; i < entry.Count; i++) _remaining.Add(entry.Prefab);
        }
    }   

}   