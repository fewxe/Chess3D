using UnityEngine;
using System.Collections.Generic;

public class Queen : Piece
{
    public Queen(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter)
        : base(prefab, startPosition, isWhite, moveFilter)
    {
        PieceValue = 9;
    }

    public override List<Move> GetMoves(Vector2Int currentPosition)
    {
        var moves = new List<Move>();
        for (int i = 1; i <= 7; i++)
        {
            moves.Add(new Move(new Vector2Int(currentPosition.x + i, currentPosition.y)));
            moves.Add(new Move(new Vector2Int(currentPosition.x - i, currentPosition.y)));
            moves.Add(new Move(new Vector2Int(currentPosition.x, currentPosition.y + i)));
            moves.Add(new Move(new Vector2Int(currentPosition.x, currentPosition.y - i)));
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
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x + i, currentPosition.y), new Vector2Int(currentPosition.x + i, currentPosition.y)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x - i, currentPosition.y), new Vector2Int(currentPosition.x - i, currentPosition.y)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x, currentPosition.y + i), new Vector2Int(currentPosition.x, currentPosition.y + i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x, currentPosition.y - i), new Vector2Int(currentPosition.x, currentPosition.y - i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x + i, currentPosition.y + i), new Vector2Int(currentPosition.x + i, currentPosition.y + i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x - i, currentPosition.y + i), new Vector2Int(currentPosition.x - i, currentPosition.y + i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x + i, currentPosition.y - i), new Vector2Int(currentPosition.x + i, currentPosition.y - i)));
            attackMoves.Add(new AttackMove(new Vector2Int(currentPosition.x - i, currentPosition.y - i), new Vector2Int(currentPosition.x - i, currentPosition.y - i)));
        }
        return attackMoves;
    }
}
