using UnityEngine;
using System.Collections.Generic;

public class Pawn : Piece
{
    public static Vector2Int? lastDoubleStepStart = null;
    public static Vector2Int? lastDoubleStepEnd = null;
    private Board board;

    public Pawn(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter, Board board)
        : base(prefab, startPosition, isWhite, moveFilter)
    {
        this.board = board;
        PieceValue = 1;
    }

    public override List<Move> GetMoves(Vector2Int currentPosition)
    {
        int direction = isWhite ? 1 : -1;
        var moves = new List<Move>
        {
            new Move(new Vector2Int(currentPosition.x, currentPosition.y + direction))
        };

        if ((isWhite && currentPosition.y == 1) || (!isWhite && currentPosition.y == 6))
        {
            moves.Add(new Move(new Vector2Int(currentPosition.x, currentPosition.y + 2 * direction)));
        }

        return moves;
    }

    public override List<AttackMove> GetAttackMoves(Vector2Int currentPosition)
    {
        int direction = isWhite ? 1 : -1;
        var attackMoves = new List<AttackMove>
        {
            new AttackMove(new Vector2Int(currentPosition.x + 1, currentPosition.y + direction), new Vector2Int(currentPosition.x + 1, currentPosition.y + direction)),
            new AttackMove(new Vector2Int(currentPosition.x - 1, currentPosition.y + direction), new Vector2Int(currentPosition.x - 1, currentPosition.y + direction))
        };

        if (lastDoubleStepEnd.HasValue && lastDoubleStepStart.HasValue)
        {
            Vector2Int lastStart = lastDoubleStepStart.Value;
            Vector2Int lastEnd = lastDoubleStepEnd.Value;

            if (Mathf.Abs(lastEnd.x - currentPosition.x) == 1 &&
                lastEnd.y == currentPosition.y &&
                Mathf.Abs(lastStart.y - lastEnd.y) == 2)
            {
                Piece target = board.GetPieceAtGrid(lastEnd);
                if (target != null && target is Pawn && target.isWhite != this.isWhite)
                {
                    Vector2Int enPassantTarget = new Vector2Int(lastEnd.x, currentPosition.y + direction);
                    Vector2Int capturePos = lastEnd;
                    attackMoves.Add(new AttackMove(enPassantTarget, capturePos));
                }
            }
        }

        return attackMoves;
    }

    public override void OnAfterMove(Vector2Int start, Vector2Int end, Board board)
    {
        base.OnAfterMove(start, end, board);

        if (Mathf.Abs(start.y - end.y) == 2)
        {
            lastDoubleStepStart = start;
            lastDoubleStepEnd = end;
        }
        else
        {
            lastDoubleStepStart = null;
            lastDoubleStepEnd = null;
        }

        if ((isWhite && end.y == 7) || (!isWhite && end.y == 0))
        {
            GameManeger manager = Object.FindFirstObjectByType<GameManeger>();
            var currentPlayer = manager.currentPlayer;
            if (currentPlayer is HumanPlayer)
            {
                var promoUI = Object.FindFirstObjectByType<PromotionUI>();
                promoUI.Show(this);
            }
            else if (currentPlayer is BotPlayer bot)
            {
                board.DestroyPiece(end);
                bot.pieces.Remove(this);

                var queen = new Queen(null, end, isWhite, moveFilter);
                board.SpawnPiece(queen, end);
                bot.pieces.Add(queen);
            }
        }
    }

}
