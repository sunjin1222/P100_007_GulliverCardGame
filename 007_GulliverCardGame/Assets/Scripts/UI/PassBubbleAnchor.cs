using UnityEngine;

public enum PassBubbleTailDirection
{
    Down,
    Up,
    Left,
    Right
}

public class PassBubbleAnchor : MonoBehaviour
{
    [SerializeField] private PassBubbleTailDirection tailDirection;
    public PassBubbleTailDirection TailDirection => tailDirection;
}
