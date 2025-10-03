using UnityEngine;
using System.Collections.Generic;

public enum GameState
{
    SelectPiece,
    SelectCell,
    Move,
    GameOver
}

public class GameManeger : MonoBehaviour
{
    public Board board;
    public GameObject GameOverMenu;

    [SerializeField] private GameObject whiteKing;
    [SerializeField] private GameObject whiteQueen;
    [SerializeField] private GameObject whiteBishop;
    [SerializeField] private GameObject whiteKnight;
    [SerializeField] private GameObject whiteRook;
    [SerializeField] private GameObject whitePawn;

    [SerializeField] private GameObject blackKing;
    [SerializeField] private GameObject blackQueen;
    [SerializeField] private GameObject blackBishop;
    [SerializeField] private GameObject blackKnight;
    [SerializeField] private GameObject blackRook;
    [SerializeField] private GameObject blackPawn;

    public GameObject tileHighlightPrefab;
    public GameObject tileAttackHighlightPrefab;

    public Player whitePlayer;
    public Player blackPlayer;
    public Player currentPlayer;
    public Player otherPlayer;

    public IGameState currentState;
    public Piece selectedPiece;
    public Vector2Int? selectedCell;

    public MoveSelector moveSelector;
    public TileSelector tileSelector;

    private void Awake() { }

    public void SpawnPieces()
    {
        IMoveFilterStrategy defaultFilter = new DefaultMoveFilter(this);
        IMoveFilterStrategy jumpFilter = new JumpMoveFilter(this);

        for (int i = 0; i <= 7; i++)
        {
            var wp = new Pawn(whitePawn, new Vector2Int(i, 1), true, defaultFilter, board);
            board.SpawnPiece(wp, new Vector2Int(i, 1));
            whitePlayer.pieces.Add(wp);

            var bp = new Pawn(blackPawn, new Vector2Int(i, 6), false, defaultFilter, board);
            board.SpawnPiece(bp, new Vector2Int(i, 6));
            blackPlayer.pieces.Add(bp);
        }

        var wq = new Queen(whiteQueen, new Vector2Int(3, 0), true, defaultFilter);
        board.SpawnPiece(wq, new Vector2Int(3, 0));
        whitePlayer.pieces.Add(wq);

        var wk = new King(whiteKing, new Vector2Int(4, 0), true, defaultFilter, board);
        board.SpawnPiece(wk, new Vector2Int(4, 0));
        whitePlayer.pieces.Add(wk);

        var wb1 = new Bishop(whiteBishop, new Vector2Int(2, 0), true, defaultFilter);
        board.SpawnPiece(wb1, new Vector2Int(2, 0));
        whitePlayer.pieces.Add(wb1);

        var wn1 = new Knight(whiteKnight, new Vector2Int(1, 0), true, jumpFilter);
        board.SpawnPiece(wn1, new Vector2Int(1, 0));
        whitePlayer.pieces.Add(wn1);

        var wr1 = new Rook(whiteRook, new Vector2Int(0, 0), true, defaultFilter);
        board.SpawnPiece(wr1, new Vector2Int(0, 0));
        whitePlayer.pieces.Add(wr1);

        var wb2 = new Bishop(whiteBishop, new Vector2Int(5, 0), true, defaultFilter);
        board.SpawnPiece(wb2, new Vector2Int(5, 0));
        whitePlayer.pieces.Add(wb2);

        var wn2 = new Knight(whiteKnight, new Vector2Int(6, 0), true, jumpFilter);
        board.SpawnPiece(wn2, new Vector2Int(6, 0));
        whitePlayer.pieces.Add(wn2);

        var wr2 = new Rook(whiteRook, new Vector2Int(7, 0), true, defaultFilter);
        board.SpawnPiece(wr2, new Vector2Int(7, 0));
        whitePlayer.pieces.Add(wr2);

        var br1 = new Rook(blackRook, new Vector2Int(0, 7), false, defaultFilter);
        board.SpawnPiece(br1, new Vector2Int(0, 7));
        blackPlayer.pieces.Add(br1);

        var bn1 = new Knight(blackKnight, new Vector2Int(1, 7), false, jumpFilter);
        board.SpawnPiece(bn1, new Vector2Int(1, 7));
        blackPlayer.pieces.Add(bn1);

        var bb1 = new Bishop(blackBishop, new Vector2Int(2, 7), false, defaultFilter);
        board.SpawnPiece(bb1, new Vector2Int(2, 7));
        blackPlayer.pieces.Add(bb1);

        var bq = new Queen(blackQueen, new Vector2Int(3, 7), false, defaultFilter);
        board.SpawnPiece(bq, new Vector2Int(3, 7));
        blackPlayer.pieces.Add(bq);

        var bk = new King(blackKing, new Vector2Int(4, 7), false, defaultFilter, board);
        board.SpawnPiece(bk, new Vector2Int(4, 7));
        blackPlayer.pieces.Add(bk);

        var bb2 = new Bishop(blackBishop, new Vector2Int(5, 7), false, defaultFilter);
        board.SpawnPiece(bb2, new Vector2Int(5, 7));
        blackPlayer.pieces.Add(bb2);

        var bn2 = new Knight(blackKnight, new Vector2Int(6, 7), false, jumpFilter);
        board.SpawnPiece(bn2, new Vector2Int(6, 7));
        blackPlayer.pieces.Add(bn2);

        var br2 = new Rook(blackRook, new Vector2Int(7, 7), false, defaultFilter);
        board.SpawnPiece(br2, new Vector2Int(7, 7));
        blackPlayer.pieces.Add(br2);
    }

    private void Start()
    {
        moveSelector = new MoveSelector();
        tileSelector = new TileSelector(board, tileHighlightPrefab, tileAttackHighlightPrefab);

        whitePlayer = new HumanPlayer("White", new List<Piece>(), tileSelector);
        blackPlayer = new BotPlayer("Black", new List<Piece>());

        SpawnPieces();
        currentPlayer = whitePlayer;
        otherPlayer = blackPlayer;
        SetState(new SelectPieceState());
    }

    private void Update()
    {
        if (currentState != null)
            currentState.Update(this);
    }

    public void SetState(IGameState newState)
    {
        if (currentState != null)
            currentState.Exit(this);
        currentState = newState;
        currentState.Enter(this);
    }

    public bool IsStalemate(bool isWhite)
    {
        if (IsKingInCheck(isWhite)) return false;

        if (IsInsufficientMaterial())
            return true;

        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                var piece = board.board[x, y];
                if (piece != null && piece.isWhite == isWhite)
                {
                    if (piece.GetFilteredMoves(board).Count > 0) return false;
                    if (piece.GetFilteredAttackMoves(board).Count > 0) return false;
                }
            }
        }
        return true;
    }

    private bool IsInsufficientMaterial()
    {
        List<Piece> allPieces = new List<Piece>();
        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                var piece = board.board[x, y];
                if (piece != null)
                    allPieces.Add(piece);
            }
        }

        if (allPieces.Count == 2 && allPieces.TrueForAll(p => p is King))
            return true;

        if (allPieces.Count == 3)
        {
            int kingCount = 0, minorCount = 0;
            foreach (var p in allPieces)
            {
                if (p is King) kingCount++;
                if (p is Bishop || p is Knight) minorCount++;
            }
            if (kingCount == 2 && minorCount == 1)
                return true;
        }

        if (allPieces.Count == 4)
        {
            int kingCount = 0, bishopCount = 0;
            List<Bishop> bishops = new List<Bishop>();
            foreach (var p in allPieces)
            {
                if (p is King) kingCount++;
                if (p is Bishop) { bishopCount++; bishops.Add((Bishop)p); }
            }
            if (kingCount == 2 && bishopCount == 2)
            {
                if (bishops.Count == 2)
                {
                    bool color1 = (bishops[0].CurrentPosition.x + bishops[0].CurrentPosition.y) % 2 == 0;
                    bool color2 = (bishops[1].CurrentPosition.x + bishops[1].CurrentPosition.y) % 2 == 0;
                    if (color1 == color2)
                        return true;
                }
            }
        }

        return false;
    }

    public bool IsKingInCheck(bool isWhite)
    {
        Piece king = null;

        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                var piece = board.board[x, y];
                if (piece != null && piece is King && piece.isWhite == isWhite)
                {
                    king = piece;
                    break;
                }
            }
        }

        if (king == null) return false;

        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                var piece = board.board[x, y];
                if (piece != null && piece.isWhite != isWhite)
                {
                    var rawAttackMoves = piece.GetAttackMoves(piece.CurrentPosition);

                    var attacks = piece.moveFilter.GetPseudoLegalAttackMoves(piece, rawAttackMoves, board);

                    foreach (var attack in attacks)
                    {
                        if (attack.TargetPosition == king.CurrentPosition)
                            return true;
                    }
                }
            }
        }

        return false;
    }



    public bool IsKingInCheckmate(bool isWhite)
    {
        if (!IsKingInCheck(isWhite))
            return false;

        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                var piece = board.board[x, y];
                if (piece != null && piece.isWhite == isWhite)
                {
                    var moves = piece.GetFilteredMoves(board);
                    if (moves.Count > 0)
                        return false;

                    var attacks = piece.GetFilteredAttackMoves(board);
                    if (attacks.Count > 0)
                        return false;
                }
            }
        }
        return true;
    }

    public void NextPlayer()
    {
        var tempPlayer = currentPlayer;
        currentPlayer = otherPlayer;
        otherPlayer = tempPlayer;
    }
}
