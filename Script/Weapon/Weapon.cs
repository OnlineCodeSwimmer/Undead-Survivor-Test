using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    
    public int id;
    public int prefabId;
    public float damage;
    public int count;
    public float speed;

    float timer;
    PlayerController playerController;

    private void Awake()
    {
        playerController = GameManager.instance.playerController;
    }

    // Update is called once per frame
    void Update()
    {
        WeaponCharacter();
    }


    public void LevelUp(float damage, int count)
    {
        this.damage = damage;
        this.count += count;

        if(id==0)
            Batch();
        playerController.BroadcastMessage("ApplyGear", SendMessageOptions.DontRequireReceiver);
    }
    public void Init(ItemData data)
    {
        //Basic Set
        name = "Weapon" + data.itemId;
        transform.parent = playerController.transform;
        transform.localPosition = Vector3.zero;
        //Property Set
        id = data.itemId;
        damage = data.baseDamage;
        count = data.baseCount;
        for(int index=0;index<GameManager.instance.pool.prefabs.Length;index++)
        {
            if (data.projectile == GameManager.instance.pool.prefabs[index])
            {
                prefabId= index;
                break;

            }//这样写是为了自动连接上poolmanager里的东西，不用每次修改都自己手动调整
        }
        switch(id)
        {
            case 0:
                speed = -150;
                Batch();
                break;
            case 1:
                speed=1f;
                break;
        }

        //手部设置
        Flip hand = playerController.hands[(int)data.itemType];
        hand.spriteRenderer.sprite = data.hand;
        hand.gameObject.SetActive(true);

        playerController.BroadcastMessage("ApplyGear",SendMessageOptions.DontRequireReceiver);
    }
    public void Batch()
    {
        Transform bullet2;
        for (int index=0;index<count; index++)
        {

            if(index<transform.childCount)
            {
                bullet2 = transform.GetChild(index);
            }
            else //解决新生产武器会错位的问题
            {
                bullet2 = GameManager.instance.pool.Get(prefabId).transform;
                bullet2.parent= transform;
            }

            bullet2.localPosition= Vector3.zero;
            bullet2.localRotation= Quaternion.identity;
            Vector3 rotVec = Vector3.forward * 360 * index / count;
            bullet2.Rotate(rotVec);
            bullet2.Translate(bullet2.up * 1.5f,Space.World);
            bullet2.GetComponent<Bullet>().Init(damage, -1,Vector3.zero);
        }
    }

    public void WeaponCharacter()
    {
        switch (id)
        {
            case 0:
                transform.Rotate(Vector3.back*speed*Time.deltaTime);
                break;
            case 1:
                timer += Time.deltaTime;
                if (timer > speed)
                {
                    timer = 0f;
                    Fire();
                }
                break;
        }
        
    }

    void Fire()
    {
        if(playerController.scanner.nearestTarget)
        {
            Vector3 targetPos= playerController.scanner.nearestTarget.position;
            Vector3 dir = targetPos - transform.position;
            dir=dir.normalized;
            Transform bullet1 = GameManager.instance.pool.Get(prefabId).transform;
            bullet1.position = transform.position;
            bullet1.rotation = Quaternion.FromToRotation(Vector3.up, dir);
            bullet1.GetComponent<Bullet>().Init(damage, count, dir);
        }
    }
}
