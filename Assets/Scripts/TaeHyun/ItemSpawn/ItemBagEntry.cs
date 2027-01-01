using System;
using UnityEngine;

/// <summary>
/// 보따리에 넣을 아이템 한 종류와 그 개수. 개수가 많을수록 그 아이템이 자주 나온다.
/// </summary>
// Serializable: 직접 만든 자료형도 인스펙터에 칸으로 보이고 값이 저장되게 한다.
[Serializable]
public struct ItemBagEntry
{
    [SerializeField] private ItemBase _prefab;

    [Tooltip("보따리를 한 번 채울 때 넣는 개수")]
    [SerializeField, Min(0)] private int _count;

    public ItemBase Prefab => _prefab;
    public int Count => _count;
}
