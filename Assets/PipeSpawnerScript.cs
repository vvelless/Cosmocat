using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject Pipe;
    public double SpawnRate;
    private double spawnTimer = 0;
    
    public float HeightOffset;

    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if(spawnTimer < SpawnRate)
        {
            spawnTimer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            spawnTimer = 0;
        }

    }

    public void SpawnPipe()
    {
        float lowestPosition = transform.position.y - HeightOffset;
        float highestPosition = transform.position.y + HeightOffset;

        Instantiate(Pipe, new Vector3(transform.position.x, Random.Range(lowestPosition, highestPosition), 0), transform.rotation);

    }
}
