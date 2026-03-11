using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Grids;
using SnakeBattleRoyale.Apples;
using SnakeBattleRoyale.Snakes;

namespace SnakeBattleRoyale.Grids
{
    public class SnakeGrid : MonoBehaviour
    {
        [Header("Grid")]
        public GridSBR grid;
        public Snake snek;

        public int length;
        public int height;

        public float offsetY;
        public float offsetX;

        public Vector2 origin;

        [Header("Sprites")]
        public Sprite appleSprite;
        public Sprite gridSprite;

        [Header("Apples")]
        public int amountOfApples;

        [Header("Sun")]
        [HideInInspector] public bool sunExist = false;
        public float sunTimer = 0.1f;

        public GameObject sun;
        private GameObject findSun;
        private GameObject parent;

        private float timer;

        public List<Apple> apples = new List<Apple>();

        [Header("Tiles")]
        public GameObject tilePrefab;
        [Header("Materials")]
        public Material glowMat;
        private void Update()
        {
            timer += Time.deltaTime;

            updateTheSun();
        }
        public void initializeGameGrid()
        {
            grid = new GridSBR(height, length, gridSprite, offsetY, offsetX);
            grid.Visualize();
        }
        public void initializeApples()
        {
            parent = new GameObject("Apples");

            for (int i = 0; i < amountOfApples; i++)
            {
                bool susBool = false;

                while (!susBool)
                {
                    Vector2 pos = grid.getTileLocation((int)Random.Range(0, grid.getWidth() - 1), (int)Random.Range(0, grid.getHeight() - 1));


                    if (apples.Count >= 1 && checkPos(pos) && checkApplePos(pos))
                    {
                        apples.Add(new Apple(pos, appleSprite, parent.transform, true));
                        susBool = true;
                    }
                    else if (apples.Count < 1 && checkPos(pos))
                    {
                        //Debug.Log("Position: " + pos + "\nSprite: " + appleSprite + "\nParent: " + parent);

                        apples.Add(new Apple(pos, appleSprite, parent.transform, true));
                        susBool = true;
                    }
                }

                susBool = false;
            }
        }

        public Apple getAppleInLocation(Vector2 location)
        {
            for (int i = 0; i < apples.Count; i++)
            {
                if (apples[i].getLocation() == location)
                    return apples[i];
            }

            return null;
        }
        public void respawnApple()
        {
            bool susBool = false;

            while (!susBool)
            {
                Vector2 pos = grid.getTileLocation((int)Random.Range(0, grid.getWidth() - 1), (int)Random.Range(0, grid.getHeight() - 1)); ;

                if (apples.Count >= 1 && checkPos(pos) && checkApplePos(pos))
                {
                    apples.Add(new Apple(pos, appleSprite, parent.transform, true));
                    susBool = true;
                }
            }
        }
        public void respawnAppleInPosition(Vector2 pos)
        {
            apples.Add(new Apple(pos, appleSprite, parent.transform, false));
        }
        public void removeAppleInLocation(Vector2 location)
        {
            for (int i = 0; i < apples.Count; i++)
            {
                if (apples[i].getLocation() == location)
                {
                    if (apples[i].isRespawnable())
                    {
                        int index = -1;

                        for (int j = 0; j < snek.gm.templateCards.Length; j++)
                        {
                            if (snek.gm.playerHand.getCard(j) == null)
                            {
                                index = j;
                                break;
                            }
                        }

                        if (index >= 0)
                        {
                            snek.gm.playerHand.drawCard(index);
                        }
                    }

                    Destroy(apples[i].getAppleObj());
                    apples.RemoveAt(i);

                    break;
                }

            }
        }
        public bool checkApplePos(Vector2 location)
        {
            for (int i = 0; i < apples.Count; i++)
            {
                //Debug.Log("Apple Pos: " + location);
                //Debug.Log("Impostor Apple Pos: " + apples[i].getLocation());

                if (location.Equals(apples[i].getLocation()))
                    return false;
            }

            return true;
        }

        public bool checkPos(Vector2 location)
        {
            for (int i = 0; i < snek.snake.Count; i++)
            {
                //Debug.Log("Apple Pos: " + location);
                //Debug.Log("Snake Pos: " + snek.snake[i].transform.position);

                //Debug.Log(snek.snake[i].name);

                if (location.Equals(snek.snake[i].transform.position))
                    return false;
            }

            return true;
        }

        public void spawnBrick(Vector2 location)
        {
            Debug.Log("Iran");
            GameObject tile = (GameObject)Instantiate(tilePrefab);

            tile.transform.position = location;
        }

        public void updateTheSun()
        {
            if (sunExist)
            {
                if (findSun == null)
                {
                    Material mat = (Material)Instantiate(glowMat);
                    mat.SetColor("_Glow", Color.yellow * 5f);
                    findSun = (GameObject)Instantiate(sun);


                    findSun.GetComponent<SpriteRenderer>().material = mat;
                    findSun.GetComponent<SpriteRenderer>().sortingOrder = 100;
                }


                if (findSun.transform.localScale.x < length * 0.75f || findSun.transform.localScale.y < height * 0.75f)
                {
                    if (findSun.transform.localScale.x < length * 0.75f && timer >= sunTimer / length)
                    {
                        findSun.transform.localScale += new Vector3(.1f, 0, 0);
                    }
                    if (findSun.transform.localScale.y < height * 0.75f && timer >= sunTimer / height)
                    {
                        findSun.transform.localScale += new Vector3(0, .1f, 0);
                    }

                    if (timer >= sunTimer / length && timer >= sunTimer / height)
                        timer = 0;

                    return;
                }

                if (timer >= 30)
                {
                    Destroy(findSun);
                    findSun = null;
                    sunExist = false;
                    timer = 0;
                }
            }

        }

    }
}

