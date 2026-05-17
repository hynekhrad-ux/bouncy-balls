using System;
using System.Globalization;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform spawnTop;
    public Transform spawnDown;
    public Transform spawnLeft;
    public Transform spawnRight;

    public GameObject ball;

    private float spawnTimeStamp;

    private int spawnRotation;
    private int spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTimeStamp = Time.time + 2f;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (spawnTimeStamp < Time.time)
        {
            SpawnBall();
            spawnTimeStamp = Time.time + 2f;
        }
    }
    void SpawnBall()
    {
        spawnPosition = UnityEngine.Random.Range(1, 5);
        spawnRotation = UnityEngine.Random.Range(0, 61);
        if (spawnPosition == 1)
        {
            Instantiate(ball, spawnTop.position, Quaternion.Euler(0,0,150+spawnRotation));
        }
        if (spawnPosition == 2)
        {
            Instantiate(ball, spawnDown.position, Quaternion.Euler(0,0,-30+spawnRotation));
        }
        if (spawnPosition == 3)
        {
            Instantiate(ball, spawnLeft.position, Quaternion.Euler(0, 0, -60-spawnRotation));
        }
        if (spawnPosition == 4)
        {
            Instantiate(ball, spawnRight.position, Quaternion.Euler(0, 0, 60 + spawnRotation));
        }
    }
}
