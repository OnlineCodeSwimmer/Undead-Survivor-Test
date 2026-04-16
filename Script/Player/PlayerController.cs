using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Vector2 moveDirection;
    public float moveSpeed;
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;   
    float horizontalInput;
    float verticalInput;
    public Scanner scanner;
    public Flip[] hands;

    public void Awake()
    {
       rb = GetComponent<Rigidbody2D>();
       spriteRenderer = GetComponent<SpriteRenderer>();
       scanner=GetComponent<Scanner>();
        hands= GetComponentsInChildren<Flip>(true);
    }
    public void FixedUpdate()
    {
        Move();
    }
    public void Move()
    {
       // if (!GameManager.instance.isLive)
           // return;
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        moveDirection=new Vector2 (horizontalInput, verticalInput).normalized;
        rb.velocity = moveSpeed*moveDirection;
        if (moveDirection.x > 0)
            spriteRenderer.flipX = false;
        if (moveDirection.x < 0)
            spriteRenderer.flipX = true;
    }

}
