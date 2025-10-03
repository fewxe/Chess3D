using UnityEngine;
using System.Collections.Generic;

public class Knight : Piece
{
    public Knight(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter)
        : base(prefab, startPosition, isWhite, moveFilter)
    {
        PieceValue = 3;
    }

    public override List<Move> GetMoves(Vector2Int currentPosition)
    {
        return new List<Move>
        {
            new Move(new Vector2Int(currentPosition.x + 2, currentPosition.y + 1)),
            new Move(new Vector2Int(currentPosition.x + 2, currentPosition.y - 1)),
            new Move(new Vector2Int(currentPosition.x - 2, currentPosition.y + 1)),
            new Move(new Vector2Int(currentPosition.x - 2, currentPosition.y - 1)),
            new Move(new Vector2Int(currentPosition.x + 1, currentPosition.y + 2)),
            new Move(new Vector2Int(currentPosition.x + 1, currentPosition.y - 2)),
            new Move(new Vector2Int(currentPosition.x - 1, currentPosition.y + 2)),
            new Move(new Vector2Int(currentPosition.x - 1, currentPosition.y - 2))
        };
    }

    public override List<AttackMove> GetAttackMoves(Vector2Int currentPosition)
    {
        var attackMoves = new List<AttackMove>();
        foreach (var move in GetMoves(currentPosition))
        {
            attackMoves.Add(new AttackMove(move.TargetPosition, move.TargetPosition));
        }
        return attackMoves;
    }
}
