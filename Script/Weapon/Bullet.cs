using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage;
    public int pierce;

    Rigidbody2D rigid;

    private void Awake()
    {
        rigid= GetComponent<Rigidbody2D>();
    }

    public void Init(float damage,int pierce, Vector3 dir)
    {
        this.damage = damage;
        this.pierce = pierce; 

        if(pierce > 0)
        {
            rigid.velocity = dir*3;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            pierce--;
            if (pierce == -1)
            {
                rigid.velocity = Vector2.zero;
                gameObject.SetActive(false);
            }
        }


    }
}
