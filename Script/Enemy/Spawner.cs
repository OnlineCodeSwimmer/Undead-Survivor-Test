using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Transform[] spwanPoint;
    public SpawnData[] spawnData;
    public int level;
    private float timer;
    public void Awake()
    {
        spwanPoint = GetComponentsInChildren<Transform>();
    }
    public void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        Spawn();

    }

    public void Spawn()
    {
        timer += Time.deltaTime;
        level = Mathf.Min(Mathf.FloorToInt(GameManager.instance.gameTime / 10f), spawnData.Length - 1);
        if (timer > spawnData[level].spawnTime)
        {
            timer = 0;
            GameObject enemy = GameManager.instance.pool.Get(0);
            enemy.transform.position = spwanPoint[Random.Range(1, spwanPoint.Length)].position;
            enemy.GetComponent<Enemy>().Init(spawnData[level]);
        }
    }

    [System.Serializable]
    public class SpawnData
    {
        public int spriteType;
        public float spawnTime;
        public int health;
        public float speed;
    }
}
