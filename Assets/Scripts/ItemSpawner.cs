using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ItemSpawner : MonoBehaviour
{
    //public int maxItemCount = 5;
    public Transform ItemParent;
    private float timeAfterSpawn;
    private float spawnRate;
    public float spawnRateMin = 5;
    public float spawnRateMax = 10;
    public List<GameObject> itemPrefabs;

    void Start()
    {
        timeAfterSpawn = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            if (GameManager.StopBuffTimer <= 0)
            {
                Instantiate(itemPrefabs[Random.Range(0, itemPrefabs.Count)],
                           new Vector3(Random.Range(-6, 6), 0.5f, Random.Range(-6, 6)), transform.rotation, ItemParent);
            }
        }
    }
}
