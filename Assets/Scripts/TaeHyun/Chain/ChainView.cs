using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 묶인 두 플레이어 사이에 사슬 고리를 늘어놓아 보여준다. 표시만 담당하고 이동 제한에는 관여하지 않는다.
/// 고리 위치는 플레이어 위치로 각 PC에서 똑같이 계산할 수 있으므로 네트워크로 공유하지 않는다.
/// </summary>
public class ChainView : MonoBehaviour
{
    [SerializeField] private GameObject _linkPrefab;

    [Tooltip("고리 사이 간격")]
    [SerializeField, Min(0.05f)] private float _linkSpacing = 0.31f;

    // 플레이어의 기준점이 발밑에 있어, 그 위치에 그대로 그리면 사슬이 바닥에 묻힌다.
    [Tooltip("플레이어 발밑에서 사슬을 거는 곳까지의 높이")]
    [SerializeField, Min(0f)] private float _height = 0.5f;

    private readonly List<GameObject> _links = new List<GameObject>();
    private Transform _startPoint;
    private Transform _endPoint;

    // 두 지점 사이에 고리를 보여주기 시작한다. 고리는 사슬의 자식이라, 사슬이 사라지면 함께 없어진다.
    public void Show(Transform start, Transform end)
    {
        _startPoint = start;
        _endPoint = end;
    }

    // LateUpdate는 모든 Update가 끝난 뒤 실행되므로, 이번 프레임에 움직인 플레이어 위치를 바로 따라간다.
    private void LateUpdate()
    {
        // 아직 연결되지 않았거나, 사슬이 풀리기 전에 한 명이 먼저 나간 경우다.
        if (_startPoint == null || _endPoint == null)
        {
            ArrangeLinks(0, Vector3.zero);
            return;
        }

        Vector3 offset = _endPoint.position - _startPoint.position;

        // 거리를 간격으로 나눠 필요한 고리 수를 구한다. 멀어지면 고리가 늘고 가까워지면 줄어든다.
        int linkCount = Mathf.FloorToInt(offset.magnitude / _linkSpacing);

        CreateMissingLinks(linkCount);
        ArrangeLinks(linkCount, offset.normalized);
    }

    // 부족한 고리만 새로 만든다. 한 번 만든 고리는 없애지 않고 켜고 끄며 다시 사용한다.
    private void CreateMissingLinks(int linkCount)
    {
        while (_links.Count < linkCount)
            _links.Add(Instantiate(_linkPrefab, transform));
    }

    // 필요한 수만큼 고리를 켜서 일정한 간격으로 놓고, 남는 고리는 끈다.
    private void ArrangeLinks(int linkCount, Vector3 direction)
    {
        for (int i = 0; i < _links.Count; i++)
        {
            // 씬이 닫히는 중에는 고리가 먼저 파괴되어 null일 수 있다.
            if (_links[i] == null) continue;

            bool isUsed = i < linkCount;
            _links[i].SetActive(isUsed);
            if (!isUsed) continue;

            // 0.5를 더해 각 고리의 중심을 자기 구간의 가운데에 둔다. 시작점은 발밑에서 _height만큼 올린 곳이다.
            Vector3 position = _startPoint.position + Vector3.up * _height + direction * ((i + 0.5f) * _linkSpacing);

            // 고리의 긴 쪽(+Z)을 사슬 방향으로 맞춘 뒤, 홀수 번째만 90도 돌려 서로 엇갈려 걸린 모양을 만든다.
            Quaternion twist = Quaternion.Euler(0f, 0f, i % 2 * 90f);
            Quaternion rotation = Quaternion.LookRotation(direction) * twist;

            _links[i].transform.SetPositionAndRotation(position, rotation);
        }
    }
}
