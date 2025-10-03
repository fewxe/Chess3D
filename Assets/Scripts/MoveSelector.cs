using System;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;


public class MoveSelector
{
    public List<Vector2Int> GetMoveTiles(Piece piece, Board board)
    {
        var moves = piece.GetFilteredMoves(board);
        var result = new List<Vector2Int>();
        foreach (var move in moves)
            result.Add(move.TargetPosition);
        return result;
    }

    public List<Vector2Int> GetAttackTiles(Piece piece, Board board)
    {
        var moves = piece.GetFilteredAttackMoves(board);
        var result = new List<Vector2Int>();
        foreach (var move in moves)
            result.Add(move.TargetPosition);
        return result;
    }
}
