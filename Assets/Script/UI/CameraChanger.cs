using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Grids;
public class CameraChanger : MonoBehaviour
{
    public Camera cam;

    public SnakeGrid sg;
    void Start()
    {
        cam.orthographicSize = (((sg.length * sg.offsetX) + (sg.height * sg.offsetY)) / 2) * (0.75f);
    }
}
