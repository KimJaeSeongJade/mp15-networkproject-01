using UnityEngine;

public class Blocker : MonoBehaviour
{
    [SerializeField] private bool _isBlockMove = true; // 움직임을 블록
    [SerializeField] private bool _isBlockExplosion = true; // 폭발을 블록
    
    public bool IsBlockMove => _isBlockMove;
    public bool IsBlockExplosion => _isBlockExplosion;
}
