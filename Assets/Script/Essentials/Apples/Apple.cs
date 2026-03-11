using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Collisions;

namespace SnakeBattleRoyale.Apples
{
    public class Apple
    {

        private Action appleAction;

        private Vector2 applePos;

        private Sprite appleSprite;

        private GameObject appleObj;
        private Transform appleParent;

        private bool respawnable;

        public Apple(Vector2 position, Sprite sprite, Transform par, bool isRespawnable)
        {
            applePos = position;
            appleSprite = sprite;
            appleParent = par;

            respawnable = isRespawnable;
            spawnApple();

        }
        public void spawnApple()
        {
            appleObj = new GameObject("Apple");

            SpriteRenderer appleSpriteRend = appleObj.AddComponent<SpriteRenderer>();
            appleSpriteRend.sprite = appleSprite;

            appleObj.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

            BoxCollider2D appleCol = appleObj.AddComponent<BoxCollider2D>();
            appleCol.size /= 2;
            //appleCol.isTrigger = true;

            appleObj.layer = LayerMask.NameToLayer("Apple");

            appleObj.transform.position = applePos;
            appleObj.transform.parent = appleParent;
            AppleComponent appleComponent = appleObj.AddComponent<AppleComponent>();
            appleComponent.apple = this;

            
        }

        public Vector2 getLocation() { return applePos; }
        public GameObject getAppleObj() { return appleObj; }
        public bool isRespawnable() { return respawnable; }
    }

    public class AppleComponent : MonoBehaviour
    {
        public Apple apple;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            ISnakeCollideApple snakeCollide = collision.GetComponent<ISnakeCollideApple>();

            if (snakeCollide != null)
            {
                snakeCollide.Collided(apple);
            }
        }
    }
}

