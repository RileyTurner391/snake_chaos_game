using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SnakeBattleRoyale.Grids
{
    public class GridSBR
    {
        private Vector2[,] tilePos;

        private int rows;
        private int cols;


        private Sprite tileSprite;

        public GridSBR(int row, int col, Sprite sprite, float offX, float offY)
        {
            tilePos = new Vector2[row, col];

            rows = row;
            cols = col;

            tileSprite = sprite;

            float offsetX = ((-(cols * offX) / 2) + (.5f * offX));
            float offsetY = ((-(rows * offY) / 2) + (.5f * offY));

            for (int i = 0; i < cols; i++)
            {
                for(int j = 0; j < rows; j++)
                {
                    tilePos[i, j] = new Vector2(offsetX, offsetY);
                    offsetY += offY;
                }

                offsetX += offX;

                offsetY = ((-(rows * offY) / 2) + (.5f * offY));
            }
        }
        public Vector2 getTileLocation(int row, int col) { return tilePos[row, col]; }
        public int getHeight() { return rows; }
        public int getWidth() { return cols; }
        public void Visualize()
        {
            GameObject gridParent = new GameObject("Grid");

            for (int i = 0; i < cols; i++)
            {
                GameObject parent = new GameObject("Column" + (i + 1));
                parent.transform.parent = gridParent.transform;

                for (int j = 0; j < rows; j++)
                {
                    GameObject tileObj = new GameObject("Tile " + (j + 1));

                    tileObj.transform.position = tilePos[i,j];
                    tileObj.transform.parent = parent.transform;

                    tileObj.AddComponent<SpriteRenderer>();
                    tileObj.GetComponent<SpriteRenderer>().sprite = tileSprite;
                    tileObj.GetComponent<SpriteRenderer>().color = Color.black;
                }
            }
        }

    }
}
