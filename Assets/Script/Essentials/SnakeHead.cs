using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Collisions;
using SnakeBattleRoyale.Apples;

namespace SnakeBattleRoyale.Snakes
{
    public class SnakeHead : MonoBehaviour, ISnakeCollide, ISnakeCollideApple
    {
        private Rigidbody2D snakeRB;
        private Snake parentSnake;

        private void Start() { snakeRB = this.GetComponent<Rigidbody2D>(); }
        public void setParentSnake(Snake snake) { parentSnake = snake; }

        public void Collided(String type)
        {
            parentSnake.die = true;
        }
        public void Collided(Apple app)
        {
            if(app != null)
            {
                Debug.Log("Jesus");

                parentSnake.sg.removeAppleInLocation(app.getLocation());
                parentSnake.sg.apples.Remove(app);

                if (app.isRespawnable())
                    parentSnake.sg.respawnApple();
                
                parentSnake.addSegment();
                parentSnake.updateSegments();
            }
        }
    }
}
