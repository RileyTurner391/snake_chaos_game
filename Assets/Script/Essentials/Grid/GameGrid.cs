using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameGrid
{
    private int length;
    private int height;

    private float offsetMultiplier;

    private Vector2 origin;

    private Row[] rows;

    private Sprite sprite;

    public GameGrid(int length, int height,Vector2 origin, Sprite sprite, float offsetMultGrid, float offsetMultRow)
    {
        float offset = 0f;

        this.length = length;
        this.height = height;
        this.origin = origin;

        offsetMultiplier = offsetMultGrid;

        this.sprite = sprite;

        rows = new Row[height];

        offset = ((-(height * offsetMultiplier) / 2)+ (.5f * offsetMultGrid));

        for(int i = 0; i < rows.Length; i++)
        {
            rows[i] = new Row(length, i, new Vector2(this.origin.x, this.origin.y + offset), this.sprite, offsetMultRow);

            offset += offsetMultiplier;
        }
    }
    public void Visualize()
    {
        GameObject parent = new GameObject("Grid");

        foreach (Row i in rows)
        {
            i.Visualize(parent);
        }
    }

    public Row getRow(int index) { return rows[index]; }
    public int getAmountOfRow() { return rows.Length; }
    public Tile getTileInRow(int rowIndex, int tileIndex) { return rows[rowIndex].getTile(tileIndex); }
}