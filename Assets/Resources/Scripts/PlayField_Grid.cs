using UnityEngine;

public class PlayField_Grid : MonoBehaviour
{
    public static GameObject[,] GameGrid { get; private set; } 
    public static GameObject[,] PlacedGrid { get; private set; } 

    public int grid_row = 5;
    public int grid_column = 5;
    public int grid_offset_mult = 1;
    public Vector2 grid_offset = Vector2.zero;

    void Awake() => GenerateGrid();

    private void GenerateGrid()
    {
        GameGrid = new GameObject[grid_row, grid_column];
        PlacedGrid = new GameObject[grid_row, grid_column];

        GameObject tile_object = (GameObject)Instantiate(Resources.Load("Prefabs/Test_VisualGridTile"));
        GameObject tile_parent = new GameObject("Grid");

        for(int row = grid_row - 1; row >= 0; row--)
        {
            GameObject tile_row_parent = new GameObject($"Row_{grid_row - row}");
            tile_row_parent.transform.parent = tile_parent.transform;

            for(int column = 0; column < grid_column; column++)
            {
                float tile_row_position = (row * grid_offset_mult) - (grid_row / 2);
                tile_row_position += grid_offset.y;
                float tile_column_position = (column * grid_offset_mult) - (grid_column / 2);
                tile_column_position += grid_offset.x;
                Vector3 tile_position = new(tile_column_position, tile_row_position, 0);

                GameObject tile = Instantiate(tile_object, tile_position, tile_object.transform.rotation);
                tile.name = $"Column_{column + 1}";
                tile.transform.parent = tile_row_parent.transform;

                GameGrid[grid_row - row - 1,column] = tile;
            }
        }

        Destroy(tile_object);
    }

    public static void PlaceOnGrid(int row, int column, GameObject placeable)
    {
        PlacedGrid[row, column] = placeable;
        print(GameGrid[row, column] == null);
        placeable.transform.position = GameGrid[row,column].transform.position;    
    }
}
