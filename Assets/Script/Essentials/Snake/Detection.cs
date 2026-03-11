using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Detection : MonoBehaviour
{
    public bool canMurderHead = true;
    public bool canMurderBody = false;
    public bool canMurderBlocks = false;

    public int uses = -1;

    private GameManager gm;

    private void Start()
    {
        gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.layer == LayerMask.NameToLayer("Snake Body") && canMurderBody))
        {
            int index = gm.snek.snake.IndexOf(collision.gameObject);
            Vector2 temp = gm.snek.snake[index].transform.position;

            gm.snek.snake.Remove(collision.gameObject);
            Destroy(collision.gameObject);

            gm.snek.updateSegmentsOnDestroy(index, temp);
            minusUses();
        }

        if(collision.gameObject.layer == LayerMask.NameToLayer("Snake Head") && canMurderHead)
        {
            gm.snek.die = true;
            minusUses();
        }

        if (collision.gameObject.tag == "Tile" && canMurderBlocks)
        {
            Destroy(collision.gameObject);
            minusUses();
        }
    }

    public void minusUses()
    {
        if(uses > -1)
            uses--;

        if(uses == 0)
            Destroy(this.gameObject);
    }
}
