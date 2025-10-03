using System;
using System.Collections.Generic;
using UnityEngine;

public class TileSelector
{
    private Board board;
    private GameObject tileHighlightPrefab;
    private GameObject tileAttackPrefab;
    private GameObject mouseHighlightTile;

    private List<GameObject> moveTiles = new List<GameObject>();
    private List<GameObject> attackTiles = new List<GameObject>();

    public TileSelector(Board board, GameObject tileHighlightPrefab, GameObject tileAttackPrefab)
    {
        this.board = board;
        this.tileHighlightPrefab = tileHighlightPrefab;
        this.tileAttackPrefab = tileAttackPrefab;
        mouseHighlightTile = board.SpawnTile(tileHighlightPrefab, new Vector2Int(0, 0), false);
    }


    public void ShowHighlight(Vector2Int gridPoint)
    {
        GameObject tile = board.SpawnTile(tileHighlightPrefab, gridPoint, false);
        moveTiles.Add(tile);
    }

    public void ShowAttackHighlight(Vector2Int gridPoint)
    {
        GameObject tile = board.SpawnTile(tileAttackPrefab, gridPoint, false);
        attackTiles.Add(tile);
    }

    public void ShowMouseHighlight(Vector2Int gridPoint)
    {
        board.MoveTile(mouseHighlightTile, gridPoint);
        board.ShowTile(mouseHighlightTile);
    }

    public void HideMouseHighlight()
    {
        board.HideTile(mouseHighlightTile);
    }

    public void HideAllTiles()
    {
        foreach (var tile in moveTiles)
        {
            board.DestroyTile(tile);
        }
        moveTiles.Clear();

        foreach (var tile in attackTiles)
        {
            board.DestroyTile(tile);
        }
        attackTiles.Clear();
    }
}
