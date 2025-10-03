using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Bishop : Piece
{
    public Bishop(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter)
        : base(prefab, startPosition, isWhite, moveFilter)
    {
        PieceValue = 3;
    }

    public override List<Move> GetMoves(Vector2Int currentPosition)
    {
        var moves = new List<Move>();
        for (int i = 1; i <= 7; i++)
        {
            moves.Add(new Move(new Vector2Int(currentPosition.x + i, currentPosition.y + i)));
            moves.Add(new Move(new Vector2Int(currentPosition.x - i, currentPosition.y + i)));
            moves.Add(new Move(new Vector2Int(currentPosition.x + i, currentPosition.y - i)));
            moves.Add(new Move(new Vector2Int(currentPosition.x - i, currentPosition.y - i)));
        }
        return moves;
    }

    public override List<AttackMove> GetAttackMoves(Vector2Int currentPosition)
    {
        var attackMoves = new List<AttackMove>();
        for (int i = 1; i <= 7; i++)
        {
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x + i, currentPosition.y + i), new Vector2Int(currentPosition.x + i, currentPosition.y + i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x - i, currentPosition.y + i), new Vector2Int(currentPosition.x - i, currentPosition.y + i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x + i, currentPosition.y - i), new Vector2Int(currentPosition.x + i, currentPosition.y - i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x - i, currentPosition.y - i), new Vector2Int(currentPosition.x - i, currentPosition.y - i)));
        }
        return attackMoves;
    }
}
