using UnityEngine;
using System.Collections.Generic;

public class King : Piece
{
    private Board board;
    private bool hasMoved = false;

    public King(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter, Board board)
        : base(prefab, startPosition, isWhite, moveFilter)
    {
        this.board = board;
        PieceValue = 1000;
    }

    public override List<Move> GetMoves(Vector2Int currentPosition)
    {
        var moves = new List<Move>
        {
            new Move(new Vector2Int(currentPosition.x + 1, currentPosition.y)),
            new Move(new Vector2Int(currentPosition.x - 1, currentPosition.y)),
            new Move(new Vector2Int(currentPosition.x, currentPosition.y + 1)),
            new Move(new Vector2Int(currentPosition.x, currentPosition.y - 1)),
            new Move(new Vector2Int(currentPosition.x + 1, currentPosition.y + 1)),
            new Move(new Vector2Int(currentPosition.x - 1, currentPosition.y + 1)),
            new Move(new Vector2Int(currentPosition.x + 1, currentPosition.y - 1)),
            new Move(new Vector2Int(currentPosition.x - 1, currentPosition.y - 1))
        };

        int y = isWhite ? 0 : 7;

        if (!hasMoved && CanCastleShort(currentPosition, y))
        {
            moves.Add(new Move(new Vector2Int(6, y)));
        }
        if (!hasMoved && CanCastleLong(currentPosition, y))
        {
            moves.Add(new Move(new Vector2Int(2, y))); 
        }

        return moves;
    }

    private bool CanCastleShort(Vector2Int currentPosition, int y)
    {
        if (currentPosition != new Vector2Int(4, y))
            return false;

        Piece rook = board.GetPieceAtGrid(new Vector2Int(7, y));
        if (rook == null || !(rook is Rook) || rook.isWhite != isWhite)
            return false;


        if (rook is Rook rookPiece && rookPiece.HasMoved())
            return false;

        for (int x = 5; x < 7; x++)
        {
            if (board.GetPieceAtGrid(new Vector2Int(x, y)) != null)
                return false;
        }

        return true;
    }

    private bool CanCastleLong(Vector2Int currentPosition, int y)
    {
        if (currentPosition != new Vector2Int(4, y))
            return false;

        Piece rook = board.GetPieceAtGrid(new Vector2Int(0, y));
        if (rook == null || !(rook is Rook) || rook.isWhite != isWhite)
            return false;

        if (rook is Rook rookPiece && rookPiece.HasMoved())
            return false;

        for (int x = 1; x < 4; x++)
        {
            if (board.GetPieceAtGrid(new Vector2Int(x, y)) != null)
                return false;
        }

        return true;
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

    public override void OnAfterMove(Vector2Int start, Vector2Int end, Board board)
    {
        hasMoved = true;

        int y = isWhite ? 0 : 7;

        if (start.x == 4 && end.x == 6 && start.y == y && end.y == y)
        {
            Piece rook = board.GetPieceAtGrid(new Vector2Int(7, y));
            if (rook is Rook)
            {
                board.MovePiece(rook, new Vector2Int(5, y));
                rook.OnAfterMove(new Vector2Int(7, y), new Vector2Int(5, y), board);
            }
        }
        else if (start.x == 4 && end.x == 2 && start.y == y && end.y == y)
        {
            Piece rook = board.GetPieceAtGrid(new Vector2Int(0, y));
            if (rook is Rook)
            {
                board.MovePiece(rook, new Vector2Int(3, y));
                rook.OnAfterMove(new Vector2Int(0, y), new Vector2Int(3, y), board);
            }
        }
        else { Debug.Log($"{start.x}, {start.y}, {end.x}, {end.y}"); };
    }

    public bool HasMoved()
    {
        return hasMoved;
    }
}
