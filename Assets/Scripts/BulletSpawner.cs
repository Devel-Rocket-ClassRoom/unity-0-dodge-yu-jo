using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public List<GameObject> bulletPrefab;

    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    private void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if(go != null)
        {
            target = go.transform;
        }

        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    private void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if(timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);

            GameObject bulletGo = Instantiate(bulletPrefab[Random.Range(0, bulletPrefab.Count)],
                transform.position, transform.rotation);
            bulletGo.transform.LookAt(target);
        }
    }
}
