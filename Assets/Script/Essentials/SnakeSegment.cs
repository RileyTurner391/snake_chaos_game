using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Collisions;
using SnakeBattleRoyale.Apples;


namespace SnakeBattleRoyale.Snakes
{
    public class SnakeSegment : MonoBehaviour, ISnakeCollide
    {
        private Rigidbody2D snakeRB;
        private Snake parentSnake;

        private void Start() { snakeRB = this.GetComponent<Rigidbody2D>(); }
        public void setParentSnake(Snake snake) { parentSnake = snake; }

        public void Collided(String type)
        {

                int index = parentSnake.snake.IndexOf(this.gameObject);
                Vector2 temp = parentSnake.snake[index].transform.position;

                parentSnake.snake.Remove(this.gameObject);
                Destroy(this.gameObject);

                parentSnake.updateSegmentsOnDestroy(index, temp);

        }
    }
}
