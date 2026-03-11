using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile
{
    private Vector2 location;

    private int indexNum1;
    private int indexNum2;

    private Sprite sprite;

    //Constructs class
    public Tile(Vector2 location, int index, int rowIndex, Sprite sprite)
    {
        this.location = location;

        indexNum1 = rowIndex;
        indexNum2 = index + 1;

        this.sprite = sprite;
    }
    //returns the location of the tile
    public Vector3 getTileOrigin() { return location; }
    public void Visualize(GameObject row)
    {
        GameObject tileObj = new GameObject("Tile " + indexNum1 + " " + indexNum2);

        tileObj.transform.position = location;
        tileObj.transform.parent = row.transform;

        tileObj.AddComponent<SpriteRenderer>();
        tileObj.GetComponent<SpriteRenderer>().sprite = sprite;
        tileObj.GetComponent<SpriteRenderer>().color = Color.black;
        //tileObj.GetComponent<SpriteRenderer>().sortingOrder = 99;

    }
}
