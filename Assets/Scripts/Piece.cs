using UnityEngine;
using System.Collections.Generic;

public abstract class Piece
{
    public GameObject prefab;
    public Vector2Int CurrentPosition { get; set; }
    public bool isWhite;

    public IMoveFilterStrategy moveFilter;
    public int PieceValue;

    public Piece(GameObject prefab, Vector2Int startPosition, bool isWhite, IMoveFilterStrategy moveFilter)
    {
        this.prefab = prefab;
        this.CurrentPosition = startPosition;
        this.isWhite = isWhite;
        this.moveFilter = moveFilter;
    }

    public virtual void OnAfterMove(Vector2Int start, Vector2Int end, Board board) { }

    public abstract List<Move> GetMoves(Vector2Int currentPosition);
    public abstract List<AttackMove> GetAttackMoves(Vector2Int currentPosition);

    public List<Move> GetFilteredMoves(Board board)
    {
        return moveFilter.FilterMoves(this, GetMoves(CurrentPosition), board);
    }

    public List<AttackMove> GetFilteredAttackMoves(Board board)
    {
        return moveFilter.FilterAttackMoves(this, GetAttackMoves(CurrentPosition), board);
    }

    public virtual Piece CloneForModel()
    {
        var clone = (Piece)this.MemberwiseClone();
        clone.prefab = null;
        return clone;
    }
}
