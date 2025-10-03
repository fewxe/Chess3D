using UnityEngine;
using System;
using System.Collections;

public class Board : MonoBehaviour
{
    public Vector3 boardPosition;
    private Quaternion boardRotation;
    private Vector3 boardScale;
    private float cellSize;
    public int boardSize = 8;

    public Piece[,] board;

    void Awake()
    {
        boardPosition = transform.position;
        boardRotation = transform.rotation;
        boardScale = transform.localScale;
        float size = GetComponent<Renderer>().bounds.size.x;
        cellSize = size / boardSize;

        board = new Piece[boardSize, boardSize];
    }

    public Vector3 BoardToWorldPosition(Vector2Int position)
    {
        return new Vector3(boardPosition.x + (position.x - 3.5f) * cellSize, boardPosition.y + 0.002f, boardPosition.z + (position.y - 3.5f) * cellSize);
    }

    public Vector2Int WorldToBoardPosition(Vector3 position)
    {
        int x = (int)Math.Round((position.x - boardPosition.x) / cellSize + 3.5f, MidpointRounding.AwayFromZero);
        int y = (int)Math.Round((position.z - boardPosition.z) / cellSize + 3.5f, MidpointRounding.AwayFromZero);
        return new Vector2Int(x, y);
    }

    public void SpawnPiece(Piece piece, Vector2Int position)
    {
        piece.prefab = Instantiate(piece.prefab);
        piece.prefab.transform.position = BoardToWorldPosition(position);
        piece.prefab.transform.localScale = boardScale;
        board[position.x, position.y] = piece;
    }

    public void MovePiece(Piece piece, Vector2Int to)
    {
        Vector2Int from = piece.CurrentPosition;
        board[from.x, from.y] = null;
        board[to.x, to.y] = piece;
        piece.CurrentPosition = to;
        piece.OnAfterMove(from, to, this);
        StartCoroutine(MovePieceAnimated(piece, to, 0.5f, 0.1f));
    }

    private IEnumerator MovePieceAnimated(Piece piece, Vector2Int to, float duration, float arcHeight)
    {
        Vector3 startPos = piece.prefab.transform.position;
        Vector3 endPos = BoardToWorldPosition(to);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            Vector3 currentPos = Vector3.Lerp(startPos, endPos, t);
            float height = 4 * arcHeight * t * (1 - t);
            currentPos.y += height;
            piece.prefab.transform.position = currentPos;
            elapsed += Time.deltaTime;
            yield return null;
        }

        piece.prefab.transform.position = endPos;
    }

    public void DestroyPiece(Vector2Int position)
    {
        Piece piece = board[position.x, position.y];
        if (piece != null)
        {
            Destroy(piece.prefab);
            board[position.x, position.y] = null;
        }
    }

    public Piece GetPieceAtGrid(Vector2Int position) 
    {
        return board[position.x, position.y];
    }

    public GameObject SpawnTile(GameObject tilePrefab, Vector2Int position, bool hide = true)
    {
        GameObject newTile = Instantiate(tilePrefab, BoardToWorldPosition(position), boardRotation * Quaternion.Euler(90, 0, 0));
        newTile.transform.localScale = boardScale * 0.005f;
        newTile.layer = LayerMask.NameToLayer("Ignore Raycast");
        if (hide)
        {
            HideTile(newTile);
        };
        return newTile;
    }

    public void DestroyTile(GameObject tile)
    {
        Destroy(tile);
    }

    public void HideTile(GameObject tile)
    {   
        tile.SetActive(false);
    }

    public void ShowTile(GameObject tile)
    {
        tile.SetActive(true);
    }

    public void MoveTile(GameObject tile, Vector2Int position)
    {
        tile.transform.position = BoardToWorldPosition(position);
    }
}