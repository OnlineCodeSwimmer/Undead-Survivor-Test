using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flip : MonoBehaviour
{

    private bool orginalFlip;
    public SpriteRenderer spriteRenderer;

    // Update is called once per frame
    public void Awake()
    {

        spriteRenderer = GetComponent<SpriteRenderer>();

    }
    private void Start()
    {
        orginalFlip = GameManager.instance.playerController.spriteRenderer.flipX;
    }
    void Update()
    {
        if (GameManager.instance.playerController.spriteRenderer.flipX != orginalFlip)
        {
            orginalFlip = GameManager.instance.playerController.spriteRenderer.flipX;
            spriteRenderer.flipX = orginalFlip;
            transform.localPosition = new Vector3(-transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
            transform.localRotation = new Quaternion(transform.localRotation.x, transform.localRotation.y, -transform.localRotation.z, transform.localRotation.w);


        }
    }
}