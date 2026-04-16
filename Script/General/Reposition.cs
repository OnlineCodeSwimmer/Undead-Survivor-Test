using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reposition : MonoBehaviour
{
    private Vector3 playerPosition;
    private float diffX;
    private float diffY;
    private float dirX;
    private float dirY;

    private void Start()
    {
       
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Area"))
            return;
        

        playerPosition = GameManager.instance.playerController.transform.position;
         diffX = Mathf.Abs(playerPosition.x - transform.position.x);
         diffY = Mathf.Abs(playerPosition.y - transform.position.y);

         dirX = GameManager.instance.playerController.moveDirection.x < 0 ? -1 : 1;
         dirY = GameManager.instance.playerController.moveDirection.y < 0 ? -1 : 1;

        switch (transform.tag)
        {
            case "Ground":
                if(diffX>diffY)
                {
                    transform.Translate(Vector3.right * dirX * 40);
                }
                else if(diffX<diffY)
                {
                    transform.Translate(Vector3.up * dirY * 40);
                }
            break;
            case "Enemy":
                if(collision.enabled)
                {
                    transform.Translate(GameManager.instance.playerController.moveDirection * 20 + new Vector2(Random.Range(-3, 3), Random.Range(-3, 3)));

                }
                break;


        }




    }
}
