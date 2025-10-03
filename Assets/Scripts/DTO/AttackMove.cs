using UnityEngine;

public class AttackMove
{
    public Vector2Int TargetPosition { get; }
    public Vector2Int CapturePosition { get; }

    public AttackMove(Vector2Int targetPosition, Vector2Int capturePosition)
    {
        TargetPosition = targetPosition;
        CapturePosition = capturePosition;
    }
}
