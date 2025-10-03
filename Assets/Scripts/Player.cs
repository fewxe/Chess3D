using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


public abstract class Player
{
    public string name;
    public List<Piece> pieces;
    public int forward = 1;

    public Player(string name, List<Piece> pieces)
    {
        this.name = name;
        this.pieces = new List<Piece>(pieces);
    }

    public abstract Piece SelectPiece(Board board);
    public abstract Vector2Int? SelectCell(Board board);
}

public class HumanPlayer : Player
{
    private TileSelector tileSelector;
    private Piece hoveredPiece;

    public HumanPlayer(string name, List<Piece> pieces, TileSelector tileSelector) : base(name, pieces)
    {
        this.tileSelector = tileSelector;
    }

    public override Piece SelectPiece(Board board)
    {
        Vector2Int? gridPoint = GetMouseBoardPosition(board);
        if (gridPoint.HasValue)
        {
            Piece piece = board.GetPieceAtGrid(gridPoint.Value);
            if (piece != null && pieces.Contains(piece))
            {
                tileSelector.ShowMouseHighlight(gridPoint.Value);
                hoveredPiece = piece;
                if (Input.GetMouseButtonDown(0))
                {
                    tileSelector.HideMouseHighlight();
                    return hoveredPiece;
                }
            }
            else
            {
                tileSelector.HideMouseHighlight();
            }
        }
        else
        {
            tileSelector.HideMouseHighlight();
        }
        return null;
    }

    public override Vector2Int? SelectCell(Board board)
    {
        Vector2Int? gridPoint = GetMouseBoardPosition(board);
        if (gridPoint.HasValue)
        {
            tileSelector.ShowMouseHighlight(gridPoint.Value);
            if (Input.GetMouseButtonDown(0))
            {
                tileSelector.HideMouseHighlight();
                return gridPoint.Value;
            }
        }
        else
        {
            tileSelector.HideMouseHighlight();
        }
        return null;
    }

    private Vector2Int? GetMouseBoardPosition(Board board)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            if (hit.collider != null && hit.collider.gameObject == board.gameObject)
            {
                Vector3 hitPoint = hit.point;
                Vector2Int gridPoint = board.WorldToBoardPosition(hitPoint);
                return gridPoint;
            }
        }
        return null;
    }
}



public class BotPlayer : Player
{
    private int maxDepth = 3;
    private Piece chosenPiece = null;
    private Vector2Int chosenMove = default;
    private Stack<MoveData> moveHistory = new Stack<MoveData>();

    public BotPlayer(string name, List<Piece> pieces) : base(name, pieces) {}

    private float moveDelay = 0.5f;
    private float lastMoveTime = -1f;
    private bool isThinking = false;
    private bool calculationFinished = false;
    private Piece calculatedPiece = null;
    private Vector2Int calculatedMove = default;

    public override Piece SelectPiece(Board board)
    {
        if (lastMoveTime < 0f)
            lastMoveTime = Time.time;

        if (Time.time - lastMoveTime < moveDelay)
            return null;

        if (!isThinking && chosenPiece == null)
        {
            isThinking = true;
            calculationFinished = false;
            calculatedPiece = null;
            calculatedMove = default;

            Task.Run(() =>
            {
                RunMinimax(board);
                calculatedPiece = chosenPiece;
                calculatedMove = chosenMove;
                calculationFinished = true;
            });
            return null;
        }

        if (calculationFinished && calculatedPiece != null)
        {
            isThinking = false;
            lastMoveTime = -1f;
            chosenPiece = null;
            chosenMove = default;
            var result = calculatedPiece;
            calculatedPiece = null;
            return result;
        }

        return null;
    }

    public override Vector2Int? SelectCell(Board board)
    {
        if (calculationFinished && calculatedMove != default)
        {
            var result = calculatedMove;
            calculatedMove = default;
            return result;
        }
        return null;
    }

    private void RunMinimax(Board board)
    {
        float bestScore = float.NegativeInfinity;
        chosenPiece = null;
        chosenMove = default;

        pieces.RemoveAll(p => p == null || board.GetPieceAtGrid(p.CurrentPosition) != p);

        foreach (Piece piece in pieces)
        {
            if (piece == null) continue;
            if (board.GetPieceAtGrid(piece.CurrentPosition) != piece) continue;

            var moves = piece.GetFilteredMoves(board);
            var attacks = piece.GetFilteredAttackMoves(board);
            if ((moves == null || moves.Count == 0) && (attacks == null || attacks.Count == 0)) continue;

            if (attacks != null)
            {
                foreach (var attack in attacks)
                {
                    Piece captured = SimulateMove(board, piece, attack.TargetPosition);

                    float score = Minimax(board, maxDepth - 1, false, float.NegativeInfinity, float.PositiveInfinity);

                    UndoSimulateMove(board, piece, captured);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        chosenPiece = piece;
                        chosenMove = attack.TargetPosition;
                    }
                }
            }

            if (moves != null)
            {
                foreach (var move in moves)
                {
                    Piece captured = SimulateMove(board, piece, move.TargetPosition);

                    float score = Minimax(board, maxDepth - 1, false, float.NegativeInfinity, float.PositiveInfinity);

                    UndoSimulateMove(board, piece, captured);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        chosenPiece = piece;
                        chosenMove = move.TargetPosition;
                    }
                }
            }
        }

        if (chosenPiece == null)
        {
            foreach (var piece in pieces)
            {
                var moves = piece.GetFilteredMoves(board);
                var attacks = piece.GetFilteredAttackMoves(board);
                if (attacks != null && attacks.Count > 0)
                {
                    chosenPiece = piece;
                    chosenMove = attacks[0].TargetPosition;
                    break;
                }
                if (moves != null && moves.Count > 0)
                {
                    chosenPiece = piece;
                    chosenMove = moves[0].TargetPosition;
                    break;
                }
            }
        }
    }


    private float Minimax(Board board, int depth, bool isMaximizing, float alpha, float beta)
    {
        if (depth == 0)
            return EvaluateBoard(board);

        if (isMaximizing)
        {
            float maxEval = float.NegativeInfinity;
            var tasks = new List<Task<float>>();

            foreach (Piece piece in pieces)
            {
                var moves = piece.GetFilteredMoves(board);
                var attacks = piece.GetFilteredAttackMoves(board);

                // Параллелим только первый уровень (глубина == maxDepth-1)
                if (depth == maxDepth - 1)
                {
                    if (attacks != null)
                    {
                        foreach (var attack in attacks)
                        {
                            var localPiece = piece;
                            var localAttack = attack;
                            tasks.Add(Task.Run(() =>
                            {
                                Piece captured = SimulateMove(board, localPiece, localAttack.TargetPosition);
                                float eval = Minimax(board, depth - 1, false, alpha, beta);
                                UndoSimulateMove(board, localPiece, captured);
                                return eval;
                            }));
                        }
                    }
                    if (moves != null)
                    {
                        foreach (var move in moves)
                        {
                            var localPiece = piece;
                            var localMove = move;
                            tasks.Add(Task.Run(() =>
                            {
                                Piece captured = SimulateMove(board, localPiece, localMove.TargetPosition);
                                float eval = Minimax(board, depth - 1, false, alpha, beta);
                                UndoSimulateMove(board, localPiece, captured);
                                return eval;
                            }));
                        }
                    }
                }
                else
                {
                    if (attacks != null)
                    {
                        foreach (var attack in attacks)
                        {
                            Piece captured = SimulateMove(board, piece, attack.TargetPosition);
                            float eval = Minimax(board, depth - 1, false, alpha, beta);
                            UndoSimulateMove(board, piece, captured);

                            maxEval = Mathf.Max(maxEval, eval);
                            alpha = Mathf.Max(alpha, eval);
                            if (beta <= alpha) break;
                        }
                    }
                    if (moves != null)
                    {
                        foreach (var move in moves)
                        {
                            Piece captured = SimulateMove(board, piece, move.TargetPosition);
                            float eval = Minimax(board, depth - 1, false, alpha, beta);
                            UndoSimulateMove(board, piece, captured);

                            maxEval = Mathf.Max(maxEval, eval);
                            alpha = Mathf.Max(alpha, eval);
                            if (beta <= alpha) break;
                        }
                    }
                }
            }

            if (tasks.Count > 0)
            {
                Task.WaitAll(tasks.ToArray());
                foreach (var t in tasks)
                {
                    float eval = t.Result;
                    maxEval = Mathf.Max(maxEval, eval);
                    alpha = Mathf.Max(alpha, eval);
                    if (beta <= alpha) break;
                }
            }

            return maxEval;
        }
        else
        {
            float minEval = float.PositiveInfinity;
            List<Piece> opponentPieces = GetOpponentPieces(board);

            foreach (Piece piece in opponentPieces)
            {
                var moves = piece.GetFilteredMoves(board);
                var attacks = piece.GetFilteredAttackMoves(board);

                if (attacks != null)
                {
                    foreach (var attack in attacks)
                    {
                        Piece captured = SimulateMove(board, piece, attack.TargetPosition);

                        float eval = Minimax(board, depth - 1, true, alpha, beta);

                        UndoSimulateMove(board, piece, captured);

                        minEval = Mathf.Min(minEval, eval);
                        beta = Mathf.Min(beta, eval);
                        if (beta <= alpha) break;
                    }
                }

                if (moves != null)
                {
                    foreach (var move in moves)
                    {
                        Piece captured = SimulateMove(board, piece, move.TargetPosition);

                        float eval = Minimax(board, depth - 1, true, alpha, beta);

                        UndoSimulateMove(board, piece, captured);

                        minEval = Mathf.Min(minEval, eval);
                        beta = Mathf.Min(beta, eval);
                        if (beta <= alpha) break;
                    }
                }
            }
            return minEval;
        }
    }

    private List<Piece> GetOpponentPieces(Board board)
    {
        List<Piece> opponentPieces = new List<Piece>();
        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                Piece p = board.GetPieceAtGrid(new Vector2Int(x, y));
                if (p != null && p.isWhite != this.pieces[0].isWhite)
                {
                    opponentPieces.Add(p);
                }
            }
        }
        return opponentPieces;
    }

    private struct MoveData
    {
        public Vector2Int From;
        public Vector2Int To;
        public Piece CapturedPiece;
    }

    private Piece SimulateMove(Board board, Piece piece, Vector2Int to)
    {
        Vector2Int from = piece.CurrentPosition;
        Piece captured = board.GetPieceAtGrid(to);

        SetPieceAtGrid(board, from, null);
        SetPieceAtGrid(board, to, piece);
        piece.CurrentPosition = to;

        moveHistory.Push(new MoveData { From = from, To = to, CapturedPiece = captured });
        return captured;
    }

    private void UndoSimulateMove(Board board, Piece piece, Piece captured)
    {
        if (moveHistory.Count == 0) return;

        MoveData lastMove = moveHistory.Pop();

        SetPieceAtGrid(board, lastMove.To, captured);
        SetPieceAtGrid(board, lastMove.From, piece);
        piece.CurrentPosition = lastMove.From;
    }

    private void SetPieceAtGrid(Board board, Vector2Int pos, Piece piece)
    {
        board.board[pos.x, pos.y] = piece;
    }

    private float EvaluateBoard(Board board)
    {
        float score = 0f;

        for (int x = 0; x < board.boardSize; x++)
        {
            for (int y = 0; y < board.boardSize; y++)
            {
                Piece p = board.GetPieceAtGrid(new Vector2Int(x, y));
                if (p == null) continue;

                float value = p.PieceValue;
                if (p.isWhite == this.pieces[0].isWhite) score += value;
                else score -= value;
            }
        }
        return score;
    }
}
