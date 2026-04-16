using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTransform : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;

    public void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
    }
    public void Update()
    {
        AnimationTransform();
    }
    public void AnimationTransform()
    {
        animator.SetFloat("velocityX", Mathf.Abs (rb.velocity.x));
        animator.SetFloat("velocityY", Mathf.Abs(rb.velocity.y));

    }
}
