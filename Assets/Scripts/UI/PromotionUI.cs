using UnityEngine;
using UnityEngine.UI;

public class PromotionUI : MonoBehaviour
{
    public GameObject panel;
    public GameManeger gameManager;
    public GameObject whiteQueenPrefab;
    public GameObject blackQueenPrefab;
    public GameObject whiteRookPrefab;
    public GameObject blackRookPrefab;
    public GameObject whiteBishopPrefab;
    public GameObject blackBishopPrefab;
    public GameObject whiteKnightPrefab;
    public GameObject blackKnightPrefab;

    private Board board;
    private Pawn currentPawn;
    private Vector2Int promotePosition;

    private void Start()
    {
        panel.SetActive(false);
        board = gameManager.board;
    }

    public void Show(Pawn pawn)
    {
        currentPawn = pawn;
        promotePosition = pawn.CurrentPosition;
        gameManager.SetState(new PromotionSelectState());
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    public void PromoteToQueen()
    {
        var piece = new Queen(
            currentPawn.isWhite ? whiteQueenPrefab : blackQueenPrefab,
            promotePosition,
            currentPawn.isWhite,
            new DefaultMoveFilter(gameManager)
        );
        PromoteTo(piece);
    }

    public void PromoteToRook()
    {
        var piece = new Rook(
            currentPawn.isWhite ? whiteRookPrefab : blackRookPrefab,
            promotePosition,
            currentPawn.isWhite,
            new DefaultMoveFilter(gameManager)
        );
        PromoteTo(piece);
    }

    public void PromoteToBishop()
    {
        var piece = new Bishop(
            currentPawn.isWhite ? whiteBishopPrefab : blackBishopPrefab,
            promotePosition,
            currentPawn.isWhite,
            new DefaultMoveFilter(gameManager)
        );
        PromoteTo(piece);
    }

    public void PromoteToKnight()
    {
        var piece = new Knight(
            currentPawn.isWhite ? whiteKnightPrefab : blackKnightPrefab,
            promotePosition,
            currentPawn.isWhite,
            new JumpMoveFilter(gameManager)
        );
        PromoteTo(piece);
    }

    private void PromoteTo(Piece piece)
    {
        board.DestroyPiece(promotePosition);
        board.SpawnPiece(piece, promotePosition);
        var player = FindFirstObjectByType<GameManeger>().currentPlayer;
        player.pieces.Remove(currentPawn);
        player.pieces.Add(piece);
        gameManager.SetState(new SelectPieceState());
        Hide();
    }
}
