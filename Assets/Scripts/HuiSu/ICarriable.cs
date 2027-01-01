using Unity.Netcode;
using UnityEngine;

/// <summary>
/// 들고 던질수 있는 물체의 공통 규격, 모두 호스트에서 호출됨
/// </summary>
public interface ICarriable
{
    /// <summary>
    /// 현재 들수 있는지 확인. 판단만 하고 상태는 바꾸지 않음
    /// </summary>
    bool CanBePickedUp(NetworkObject picker);

    /// <summary>
    /// 들기에 성공했을 때 호출
    /// </summary>
    void OnPickedUp(NetworkObject picker);

    /// <summary>
    /// 목표 칸에 도착했을때 호출
    /// 던진뒤 착지, 들려진 뒤 mover의 좌표로 옮겨짐, 들린채 좌표 이동 하는 3가지 경우
    /// </summary>
    /// <param name="cell">던지기 도착 칸</param>
    /// <param name="mover">던지거나 든 사람</param>
    void OnArrived(Vector2Int cell, NetworkObject mover);
}
