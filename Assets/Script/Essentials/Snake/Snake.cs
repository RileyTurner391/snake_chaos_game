using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Grids;
using SnakeBattleRoyale.Apples;

namespace SnakeBattleRoyale.Snakes
{
    public class Snake : MonoBehaviour
    {
        [HideInInspector] public bool[] canMoveBools = new bool[4];
        private bool[] tailBools = new bool[4];
        [HideInInspector] public RaycastHit2D[] hits;
        [HideInInspector] public RaycastHit2D[] hitsTail;

        public float timer = 0;
        public float moveDelay = .25f;

        public int segments = 0;

        private int positionLengthIndex = 1;
        private int positionHeightIndex = 0;

        //private GameObject snakeHeadSegment;
        //private GameObject snakeSegment;
        //private GameObject snakeFootSegment;
        private GameObject snakeObject;

        public Sprite snakeHeadSprite;
        public Sprite snakeBodySprite;
        public Sprite snakeFootSprite;

        public SnakeGrid sg;
        public GameManager gm;

        public List<GameObject> snake = new List<GameObject>();

        private Vector2 temp;
        private Vector2 temp2;

        public LayerMask raycastMask;
        public LayerMask tailMask;

        public Card card;

        private bool canCheckCard = true;
        private bool moveUp = false;
        private bool moveDown = false;
        private bool moveLeft = false;
        private bool moveRight = false;

        public bool usedCard = false;

        public bool die = false;

        public GameObject ballPrefab;

        [Header("Cards To Add In Deck")]
        public Card appleCard;

        private void Awake()
        {
            sg.initializeGameGrid();
        }

        private void Start()
        {
            createSnake();

            sg.initializeApples();
        }

        private void Update()
        {
            timer += Time.deltaTime;

            prepareMovement();
            turnMovement();

            if (die)
            {
                for (int i = 0; i < snake.Count; i++)
                {
                    snake[i].GetComponent<SpriteRenderer>().color = Color.red;
                }
            }

            Debug.DrawRay(snake[snake.Count - 1].transform.position, Vector2.up, Color.red);
            Debug.DrawRay(snake[snake.Count - 1].transform.position, Vector2.down, Color.red);
            Debug.DrawRay(snake[snake.Count - 1].transform.position, Vector2.left, Color.red);
            Debug.DrawRay(snake[snake.Count - 1].transform.position, Vector2.right, Color.red);
        }

        public void turnMovement()
        {
            hits = new RaycastHit2D[]
            {
            Physics2D.Raycast(snake[0].transform.position, Vector2.up, sg.offsetY, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.down, sg.offsetY, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.left, sg.offsetX, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.right, sg.offsetX, raycastMask)
            };

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].collider != null)
                    canMoveBools[i] = true;
                else
                    canMoveBools[i] = false;
            }

            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && !canMoveBools[0])
            {
                moveUp = true;
                moveDown = false;
                moveLeft = false;
                moveRight = false;
            }

            if ((Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) && !canMoveBools[1])
            {
                moveDown = true;
                moveUp = false;
                moveLeft = false;
                moveRight = false;
            }

            if ((Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) && !canMoveBools[2])
            {
                moveLeft = true;
                moveDown = false;
                moveUp = false;
                moveRight = false;
            }

            if ((Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) && !canMoveBools[3])
            {
                moveRight = true;
                moveDown = false;
                moveLeft = false;
                moveUp = false;
            }

        }
        public void prepareMovement()
        {
            hits = new RaycastHit2D[]
            {
            Physics2D.Raycast(snake[0].transform.position, Vector2.up, 1f, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.down, 1f, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.left, 1f, raycastMask),
            Physics2D.Raycast(snake[0].transform.position, Vector2.right, 1f, raycastMask)
            };

            for (int i = 0; i < hits.Length; i++)
            {
                //Debug.Log(hits[i].collider);

                if (hits[i].collider != null)
                    canMoveBools[i] = true;
                else
                    canMoveBools[i] = false;
            }


            if (timer >= moveDelay)
            {
                checkSnakeDeath();

                if (!die)
                {
                    Movement();
                    timer = 0;
                }
            }
        }
        public void Movement()
        {
            if (moveUp && positionHeightIndex + 1 < sg.grid.getHeight())
            {
                temp = snake[0].transform.position;
                temp2 = snake[0].transform.position;

                positionHeightIndex++;

                snake[0].transform.position = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);

                updateSegments();
            }

            if (moveDown && positionHeightIndex - 1 >= 0)
            {
                temp = snake[0].transform.position;
                temp2 = snake[0].transform.position;

                positionHeightIndex--;

                snake[0].transform.position = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);

                updateSegments();
            }

            if (moveLeft && positionLengthIndex - 1 >= 0)
            {
                temp = snake[0].transform.position;
                temp2 = snake[0].transform.position;

                positionLengthIndex--;

                snake[0].transform.position = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);

                updateSegments();
            }

            if (moveRight && positionLengthIndex + 1 < sg.grid.getWidth())
            {
                temp = snake[0].transform.position;
                temp2 = snake[0].transform.position;

                positionLengthIndex++;

                snake[0].transform.position = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);

                updateSegments();
            }
        }
        public void createSnake()
        {
            snakeObject = new GameObject("Snake");

            snake.Add(new GameObject("Snake Head"));
            snake.Add(new GameObject("Snake Tail"));

            SnakeHead snakeHead = snake[0].AddComponent<SnakeHead>();
            snakeHead.setParentSnake(this);

            SpriteRenderer snekRend1 = snake[0].AddComponent<SpriteRenderer>();
            snekRend1.sprite = snakeHeadSprite;
            snekRend1.color = Color.green;
            snekRend1.sortingOrder = 5;

            Collider2D snekCollider = snake[0].AddComponent<BoxCollider2D>();
            snekCollider.isTrigger = true;

            snake[0].transform.parent = snakeObject.transform;

            snake[0].layer = LayerMask.NameToLayer("Snake Head");

            SnakeSegment snakeSeg = snake[1].AddComponent<SnakeSegment>();
            snakeSeg.setParentSnake(this);

            SpriteRenderer snekRend2 = snake[1].AddComponent<SpriteRenderer>();
            snekRend2.sprite = snakeFootSprite;
            snekRend2.sortingOrder = 5;
            snekRend2.color = Color.green;

            snake[1].AddComponent<BoxCollider2D>();

            snake[1].layer = LayerMask.NameToLayer("Snake Body");
            snake[1].transform.parent = snakeObject.transform;

            snake[0].transform.position = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);
            snake[1].transform.position = sg.grid.getTileLocation(positionLengthIndex - 1, positionHeightIndex);

            snake[0].AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            snake[1].AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        }

        public void updateSegments()
        {
            if (snake.Count - 1 != 0)
                snake[snake.Count - 1].GetComponent<SpriteRenderer>().sprite = snakeFootSprite;

            for (int i = 1; i < snake.Count; i++)
            {
                temp2 = snake[i].transform.position;
                snake[i].transform.position = temp;

                if (i != snake.Count - 1)
                    snake[i].GetComponent<Collider2D>().tag = "Untagged";

                temp = temp2;
            }

            updateTail();

            temp = snake[0].transform.position;
        }
        public void updateSegmentsOnDestroy(int index, Vector2 firstTemp)
        {
            Debug.Log("Have you tried turning it off and on again?");

            if (snake.Count - 1 != 0)
                snake[snake.Count - 1].GetComponent<SpriteRenderer>().sprite = snakeFootSprite;

            temp = firstTemp;

            for (int i = index; i < snake.Count; i++)
            {
                temp2 = snake[i].transform.position;
                snake[i].transform.position = temp;
                if (i != snake.Count - 1)
                    snake[i].GetComponent<Collider2D>().tag = "Untagged";
                temp = temp2;
            }

            updateTail();

            temp = snake[0].transform.position;
        }
        public void addSegment()
        {
            Vector2 tailPos = snake[snake.Count - 1].transform.position;
            temp2 = snake[snake.Count - 1].transform.position;
            segments++;

            GameObject targetSnakeSeg = new GameObject("Snake Body " + segments);

            Transform snakeTrans = targetSnakeSeg.transform;

            snakeTrans.parent = snakeObject.transform;
            snakeTrans.SetSiblingIndex(1);
            snakeTrans.position = temp2;

            SpriteRenderer snekRend = targetSnakeSeg.AddComponent<SpriteRenderer>();
            snekRend.sprite = snakeBodySprite;
            snekRend.color = Color.green;
            snekRend.sortingOrder = 5;

            Collider2D snekCollider = targetSnakeSeg.AddComponent<BoxCollider2D>();
            snekCollider.isTrigger = true;

            targetSnakeSeg.layer = LayerMask.NameToLayer("Snake Body");

            targetSnakeSeg.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

            SnakeSegment snakeSeg = targetSnakeSeg.AddComponent<SnakeSegment>();
            snakeSeg.setParentSnake(this);

            snake.Insert(snake.Count - 1, targetSnakeSeg);

            temp = snake[1].transform.position;

            updateTail();
            
            if (tailBools[0])
                tailPos.y -= sg.offsetY;
            else if (tailBools[1])
                tailPos.y += sg.offsetY;
            else if (tailBools[2])
                tailPos.x -= sg.offsetX;
            else if (tailBools[3])
                tailPos.x -= sg.offsetX;
            
            Debug.Log("Tail Pos: " + tailPos);
            Debug.Log("Actual Tail Pos: " + snake[snake.Count - 1].transform.position);
            snake[snake.Count - 1].transform.position = tailPos;
        }

        private void checkSnakeDeath()
        {
            if ((moveUp && (canMoveBools[0] || positionHeightIndex + 1 >= sg.grid.getHeight())
                || (moveDown && (canMoveBools[1] || positionHeightIndex - 1 < 0))
                || (moveLeft && (canMoveBools[2] || positionLengthIndex - 1 < 0))
                || (moveRight && (canMoveBools[3] || positionLengthIndex + 1 >= sg.grid.getWidth()))))
            {
                die = true;
            }
            LinkedList<float> gay = new LinkedList<float>();
        }
     
        public void updateTail()
        {
            snake[snake.Count - 1].tag = "Tail";

            Vector2 tailPos = snake[snake.Count - 1].transform.position;
            Vector2 segPos = snake[snake.Count - 2].transform.position;

            bool up = false;
            bool down = false;
            bool left = false;
            bool right = false;

            if (tailPos.y - segPos.y == -1)
                up = true;
            if (tailPos.y - segPos.y == 1)
                down = true;
            if (tailPos.x - segPos.x == 1)
                left = true;
            if (tailPos.x - segPos.x == -1)
                right = true;

            tailBools[0] = up;
            tailBools[1] = down;
            tailBools[2] = right;
            tailBools[3] = left;

            /*
            Collider2D target = snake[snake.Count - 2].GetComponent<Collider2D>();

            hitsTail = new RaycastHit2D[]
            {
                Physics2D.Raycast(tailPos, Vector2.up, sg.offsetY, tailMask),
                Physics2D.Raycast(tailPos, Vector2.down, sg.offsetY, tailMask),
                Physics2D.Raycast(tailPos, Vector2.left, sg.offsetX, tailMask),
                Physics2D.Raycast(tailPos, Vector2.right, sg.offsetX, tailMask)
            };

            for (int i = 0; i < hits.Length; i++)
            {
                if (hitsTail[i].collider != null && hitsTail[i].collider.tag != "Tail")
                    tailBools[i] = true;
                else
                    tailBools[i] = false;
            }
            */
        }

        public void giveSnakeCard(Card _card)
        {
            card = _card;
        }

        public void useCard(Card _card, int cardIndex)
        {
            if (_card == null)
                return;

            if (gm.upgrading && _card.getType() == 1)
            {
                gm.upgradeACard(_card, cardIndex);

                return;
            }


            if (_card.id == 1) //Portable Apple
            {
                Vector2 tileLocation = sg.grid.getTileLocation(positionLengthIndex, positionHeightIndex);

                if (moveUp && positionHeightIndex + 1 < sg.grid.getHeight())
                {
                    tileLocation.y += sg.offsetY;

                    if (sg.getAppleInLocation(tileLocation) == null)
                    {
                        sg.respawnAppleInPosition(tileLocation);
                        usedCard = true;
                    }
                }
                else if (moveDown && positionHeightIndex - 1 >= 0)
                {
                    tileLocation.y -= sg.offsetY;

                    if (sg.getAppleInLocation(tileLocation) == null)
                    {
                        sg.respawnAppleInPosition(tileLocation);
                        usedCard = true;
                    }
                }
                else if (moveLeft && positionLengthIndex - 1 >= 0)
                {
                    tileLocation.x -= sg.offsetX;

                    if (sg.getAppleInLocation(tileLocation) == null)
                    {
                        sg.respawnAppleInPosition(tileLocation);
                        usedCard = true;
                    }
                }
                else if (moveRight && positionLengthIndex + 1 < sg.grid.getHeight())
                {
                    tileLocation.x += sg.offsetX;

                    if (sg.getAppleInLocation(tileLocation) == null)
                    {
                        sg.respawnAppleInPosition(tileLocation);
                        usedCard = true;
                    }
                }
                else
                    return;
            }
            if (_card.id == 2) //The Empress
            {
                usedCard = true;

                sg.amountOfApples += 2;

                sg.respawnApple();
                sg.respawnApple();

                gm.addCardInDeck(appleCard, 5);
            }

            if (_card.id == 3) //The Sun
            {
                if (!sg.sunExist)
                {
                    usedCard = true;
                    sg.sunExist = true;
                }
            }

            if (_card.id == 4) //Portable Tile
            {
                Vector2 positionOfTile = snake[snake.Count - 1].transform.position;

                if (tailBools[0] && positionHeightIndex - 1 >= 0) //
                {
                    positionOfTile.y -= sg.offsetY;
                    sg.spawnBrick(positionOfTile);
                    usedCard = true;
                }
                else if (tailBools[1] && positionHeightIndex + 1 < sg.grid.getHeight())
                {
                    positionOfTile.y += sg.offsetY;
                    sg.spawnBrick(positionOfTile);
                    usedCard = true;
                }
                else if (tailBools[2] && positionLengthIndex + 1 < sg.grid.getWidth())
                {
                    positionOfTile.x -= sg.offsetX;
                    sg.spawnBrick(positionOfTile);
                    usedCard = true;
                }
                else if (tailBools[3] && positionLengthIndex - 1 >= 0)
                {
                    positionOfTile.x += sg.offsetX;
                    sg.spawnBrick(positionOfTile);
                    usedCard = true;
                }
                else
                    return;
            }

            if (_card.id == -1) //Back
            {
                gm.stopUpgradeUI(cardIndex);

                //usedCard = true;
            }

            if (_card.id == 5) //Upgrade
            {
                gm.upgradeUI(cardIndex);

                //usedCard = true;
            }

            if (_card.id == 6) //Apple Pie
            {

            }

            if (_card.id == 7) //Ball
            {
                GameObject ball = null;

                Vector2 ballOrigin = snake[0].transform.position;

                if (moveUp)
                {
                    ballOrigin.y += 1.5f;

                    ball = (GameObject)Instantiate(ballPrefab, ballOrigin, Quaternion.Euler(0, 0, 0));
                    ball.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, 1000f));

                    usedCard = true;
                }
                else if (moveDown)
                {
                    ballOrigin.y -= 1.5f;

                    ball = (GameObject)Instantiate(ballPrefab, ballOrigin, Quaternion.Euler(0, 0, 0));
                    ball.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, -1000f));

                    usedCard = true;
                }
                else if (moveLeft)
                {
                    ballOrigin.x -= 1.5f;

                    ball = (GameObject)Instantiate(ballPrefab, ballOrigin, Quaternion.Euler(0, 0, 0));
                    ball.GetComponent<Rigidbody2D>().AddForce(new Vector2(-1000f, 0));

                    usedCard = true;
                }
                else if (moveRight)
                {
                    ballOrigin.x += 1.5f;

                    ball = (GameObject)Instantiate(ballPrefab, ballOrigin, Quaternion.Euler(0, 0, 0));
                    ball.GetComponent<Rigidbody2D>().AddForce(new Vector2(1000f, 0));

                    usedCard = true;
                }
                else
                    return;
            }
        }
    }
}

