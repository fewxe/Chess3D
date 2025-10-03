using UnityEngine;

public class Move
{
    public Vector2Int TargetPosition { get; }

    public Move(Vector2Int targetPosition)
    {
        TargetPosition = targetPosition;
    }
}
