using System.Collections.Generic;
using UnityEngine;

public interface IMoveFilterStrategy
{
    List<Move> FilterMoves(Piece piece, List<Move> moves, Board board);
    List<AttackMove> FilterAttackMoves(Piece piece, List<AttackMove> moves, Board board);

    List<Move> GetPseudoLegalMoves(Piece piece, List<Move> moves, Board board);
    List<AttackMove> GetPseudoLegalAttackMoves(Piece piece, List<AttackMove> moves, Board board);
}


public abstract class BaseMoveFilter : IMoveFilterStrategy
{
    protected readonly GameManeger manager;

    public BaseMoveFilter(GameManeger manager)
    {
        this.manager = manager;
    }

    protected bool IsWithinBounds(Vector2Int pos, int size) =>
        pos.x >= 0 && pos.x < size && pos.y >= 0 && pos.y < size;

    protected bool IsLegalMove(Piece piece, Vector2Int targetPos, Board board)
    {
        Vector2Int originalPos = piece.CurrentPosition;
        Piece captured = board.GetPieceAtGrid(targetPos);

        board.board[originalPos.x, originalPos.y] = null;
        board.board[targetPos.x, targetPos.y] = piece;
        piece.CurrentPosition = targetPos;

        bool isLegal = manager == null || !manager.IsKingInCheck(piece.isWhite);

        board.board[originalPos.x, originalPos.y] = piece;
        board.board[targetPos.x, targetPos.y] = captured;
        piece.CurrentPosition = originalPos;

        return isLegal;
    }

    public List<Move> FilterMoves(Piece piece, List<Move> moves, Board board)
    {
        var pseudoLegal = GetPseudoLegalMoves(piece, moves, board);
        var legalMoves = new List<Move>();

        foreach (var move in pseudoLegal)
        {
            if (IsLegalMove(piece, move.TargetPosition, board))
                legalMoves.Add(move);
        }

        return legalMoves;
    }

    public List<AttackMove> FilterAttackMoves(Piece piece, List<AttackMove> moves, Board board)
    {
        var pseudoLegal = GetPseudoLegalAttackMoves(piece, moves, board);
        var legalMoves = new List<AttackMove>();

        foreach (var move in pseudoLegal)
        {
            if (IsLegalMove(piece, move.TargetPosition, board))
                legalMoves.Add(move);
        }

        return legalMoves;
    }

    public abstract List<Move> GetPseudoLegalMoves(Piece piece, List<Move> moves, Board board);
    public abstract List<AttackMove> GetPseudoLegalAttackMoves(Piece piece, List<AttackMove> moves, Board board);
}

public class DefaultMoveFilter : BaseMoveFilter
{
    public DefaultMoveFilter(GameManeger manager) : base(manager) { }

    public override List<Move> GetPseudoLegalMoves(Piece piece, List<Move> moves, Board board)
    {
        var filtered = new List<Move>();
        foreach (var move in moves)
        {
            var pos = move.TargetPosition;
            if (!IsWithinBounds(pos, board.boardSize)) continue;

            var direction = pos - piece.CurrentPosition;
            int steps = Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y));
            Vector2Int step = new Vector2Int(
                direction.x == 0 ? 0 : direction.x / Mathf.Abs(direction.x),
                direction.y == 0 ? 0 : direction.y / Mathf.Abs(direction.y)
            );

            bool isBlocked = false;
            for (int i = 1; i <= steps; i++)
            {
                Vector2Int intermediate = piece.CurrentPosition + step * i;
                if (!IsWithinBounds(intermediate, board.boardSize)) break;

                var obstacle = board.GetPieceAtGrid(intermediate);
                if (obstacle != null)
                {
                    isBlocked = true;
                    break;
                }
            }

            if (!isBlocked)
                filtered.Add(move);
        }

        return filtered;
    }

    public override List<AttackMove> GetPseudoLegalAttackMoves(Piece piece, List<AttackMove> moves, Board board)
    {
        var filtered = new List<AttackMove>();
        foreach (var move in moves)
        {
            if (!IsWithinBounds(move.TargetPosition, board.boardSize) ||
                !IsWithinBounds(move.CapturePosition, board.boardSize))
                continue;

            var direction = move.CapturePosition - piece.CurrentPosition;
            int steps = Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y));
            Vector2Int step = new Vector2Int(
                direction.x == 0 ? 0 : direction.x / Mathf.Abs(direction.x),
                direction.y == 0 ? 0 : direction.y / Mathf.Abs(direction.y)
            );

            bool isBlocked = false;
            for (int i = 1; i < steps; i++)
            {
                Vector2Int intermediate = piece.CurrentPosition + step * i;
                if (!IsWithinBounds(intermediate, board.boardSize)) break;

                if (board.GetPieceAtGrid(intermediate) != null)
                {
                    isBlocked = true;
                    break;
                }
            }

            var capturePiece = board.GetPieceAtGrid(move.CapturePosition);
            if (!isBlocked && capturePiece != null && capturePiece.isWhite != piece.isWhite)
            {
                filtered.Add(move);
            }
        }
        return filtered;
    }
}

public class JumpMoveFilter : BaseMoveFilter
{
    public JumpMoveFilter(GameManeger manager) : base(manager) { }

    public override List<Move> GetPseudoLegalMoves(Piece piece, List<Move> moves, Board board)
    {
        var filtered = new List<Move>();
        foreach (var move in moves)
        {
            if (!IsWithinBounds(move.TargetPosition, board.boardSize))
                continue;

            if (board.GetPieceAtGrid(move.TargetPosition) == null)
                filtered.Add(move);
        }
        return filtered;
    }

    public override List<AttackMove> GetPseudoLegalAttackMoves(Piece piece, List<AttackMove> moves, Board board)
    {
        var filtered = new List<AttackMove>();
        foreach (var move in moves)
        {
            if (!IsWithinBounds(move.TargetPosition, board.boardSize) ||
                !IsWithinBounds(move.CapturePosition, board.boardSize))
                continue;

            var targetPiece = board.GetPieceAtGrid(move.CapturePosition);
            if (targetPiece != null && targetPiece.isWhite != piece.isWhite)
                filtered.Add(move);
        }
        return filtered;
    }
}
