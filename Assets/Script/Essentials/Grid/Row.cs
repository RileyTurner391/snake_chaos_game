using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Row
{
    private int length;
    private int index;

    private float offsetMultiplier;

    private Vector2 origin;

    private Tile[] tiles;

    private Sprite sprite;
    public Row(int length, int index, Vector2 origin, Sprite sprite, float offsetMult)
    {
        float offset = 0f;

        this.length = length;
        this.index = index + 1;

        offsetMultiplier = offsetMult; 

        this.origin = origin;

        this.sprite = sprite;

        offset = (-(length * offsetMultiplier) / 2) + (.5f * offsetMult);

        tiles = new Tile[length];
        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = new Tile(new Vector2(this.origin.x + offset, this.origin.y), i, this.index, this.sprite);

            offset += offsetMultiplier;
        }
    }
    public void Visualize(GameObject grid)
    {
        GameObject parent = new GameObject("Row " + index);

        parent.transform.parent = grid.transform;

        foreach (Tile i in tiles)
        {
            i.Visualize(parent);
        }
    }

    public Tile getTile(int index) { return tiles[index]; }
    public int getAmountOfTiles() { return tiles.Length; }

    public Tile getRandomTile()
    {
        return tiles[(int)Random.Range(0, tiles.Length)];
    }
}