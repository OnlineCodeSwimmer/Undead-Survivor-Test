using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static Spawner;

public class Enemy : MonoBehaviour
{
    private float speed;
    private float health;
    private float maxHealth;
    private Collider2D coll;
    private SpriteRenderer spriteRenderer;
    public RuntimeAnimatorController[] animCon;
    public Transform target;
    public Animator anim;
    public bool isLive;
    public Rigidbody2D rig;
    public bool isHurt;

    public void Awake()
    {
        coll=GetComponent<Collider2D>();    
        rig= GetComponent<Rigidbody2D>();
        anim= GetComponent<Animator>();
        spriteRenderer= GetComponent<SpriteRenderer>();
    }

    public void FixedUpdate()
    {
         if(isLive&&!isHurt) 
        {
            Move();
        }
    }

    public void  Move()
    {
        Vector2 dir = (target.position - transform.position).normalized;
        rig.velocity = dir * speed;
        if(dir.x>0)
            transform.localScale= new Vector3(1, 1, 1);
        if (dir.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);

    }
    public void OnEnable()
    {
        target = GameManager.instance.playerController.transform;
        isLive= true;
        gameObject.layer = LayerMask.NameToLayer("Enemy");

        spriteRenderer.sortingOrder = 2;
        anim.SetBool("dead", false);
        health = maxHealth;

     
    }
    public void Init(SpawnData data)
    {
        anim.runtimeAnimatorController = animCon[data.spriteType];
        speed= data.speed;
        maxHealth = data.health;
        health=data.health;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            health -= collision.GetComponent<Bullet>().damage;
            
            if (health > 0)
            {
               
                rig.velocity = Vector2.zero;
                anim.SetTrigger("hit");
                KnockBack();
                isHurt = true;
            }
            else
            {
                isLive = false;
                gameObject.layer = LayerMask.NameToLayer("DeadEnemy");
                rig.velocity= Vector2.zero;
                spriteRenderer.sortingOrder = 1;
                anim.SetBool("dead",true);
                GameManager.instance.kill++;
                GameManager.instance.GetExp();
            }
            
        }


        }
        public void KnockBack()
    {
        Vector3 playerPos=GameManager.instance.playerController.transform.position;
        Vector3 dirVec=transform.position - playerPos;
        rig.AddForce(dirVec.normalized*10,ForceMode2D.Impulse);
    }
    public void Dead()
    {
        gameObject.SetActive(false);
    }

}
