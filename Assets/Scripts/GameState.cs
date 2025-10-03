using System.Collections.Generic;
using UnityEngine;

public interface IGameState
{
    void Enter(GameManeger manager);
    void Update(GameManeger manager);
    void Exit(GameManeger manager);
}

public class SelectPieceState : IGameState
{
    public void Enter(GameManeger manager) { }

    public void Update(GameManeger manager)
    {
        manager.selectedPiece = manager.currentPlayer.SelectPiece(manager.board);
        if (manager.selectedPiece == null) return;
    
        var moveTiles = manager.moveSelector.GetMoveTiles(manager.selectedPiece, manager.board);
        var attackTiles = manager.moveSelector.GetAttackTiles(manager.selectedPiece, manager.board);

        manager.tileSelector.HideAllTiles();

        foreach (var pos in moveTiles)
            manager.tileSelector.ShowHighlight(pos);
        foreach (var pos in attackTiles)
            manager.tileSelector.ShowAttackHighlight(pos);

        manager.SetState(new SelectCellState());
    }

    public void Exit(GameManeger manager) { }
}


public class SelectCellState : IGameState
{
    public SelectCellState() { }

    public void Enter(GameManeger manager) { }

    public void Update(GameManeger manager)
    {
        manager.selectedCell = manager.currentPlayer.SelectCell(manager.board);
        if (manager.selectedCell == null) return;

        var validMoves = manager.selectedPiece.GetFilteredMoves(manager.board);
        var validAttacks = manager.selectedPiece.GetFilteredAttackMoves(manager.board);
        if (validMoves.Count == 0 && validAttacks.Count == 0)
        {
            manager.tileSelector.HideAllTiles();
            manager.SetState(new SelectPieceState());
            return;
        }
        
        var startPosition = manager.selectedPiece.CurrentPosition;

        var move = validMoves.Find(m => m.TargetPosition == manager.selectedCell);
        var attackMove = validAttacks.Find(a => a.TargetPosition == manager.selectedCell);

        if (attackMove != null)
        {
            manager.board.DestroyPiece(attackMove.CapturePosition);
            manager.board.MovePiece(manager.selectedPiece, attackMove.TargetPosition);
        }
        else if (move != null)
        {
            manager.board.MovePiece(manager.selectedPiece, move.TargetPosition);
        }
        else if (manager.board.GetPieceAtGrid((Vector2Int)manager.selectedCell)?.isWhite == manager.selectedPiece.isWhite)
        {
            manager.SetState(new SelectPieceState());
            return;
        }
        else
        {
            return;
        }

        if (manager.IsKingInCheckmate(!manager.currentPlayer.pieces[0].isWhite))
        {
            manager.SetState(new GameOverState("Checkmate! " + (manager.currentPlayer.pieces[0].isWhite ? "White" : "Black") + " wins!"));
        }
        else if (manager.IsStalemate(!manager.currentPlayer.pieces[0].isWhite))
        {
            manager.SetState(new GameOverState("Stalemate!"));
        }
        else if (manager.currentState is not PromotionSelectState)
        {
            manager.NextPlayer();
            manager.SetState(new SelectPieceState());
        }
        
    }

    public void Exit(GameManeger manager)
    {
        manager.tileSelector.HideAllTiles();
    }
}


public class GameOverState : IGameState
{
    private string message;

    public GameOverState(string message)
    {
        this.message = message;
    }

    public void Enter(GameManeger manager)
    {
        Debug.Log(message);
        manager.GameOverMenu.SetActive(true);
        var text = manager.GameOverMenu.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        text.text = message;
    }

    public void Update(GameManeger manager) { }

    public void Exit(GameManeger manager) { }
}

public class PromotionSelectState : IGameState
{
    public void Enter(GameManeger manager) { }

    public void Update(GameManeger manager) { }

    public void Exit(GameManeger manager)
    {
        manager.NextPlayer();
    }
}