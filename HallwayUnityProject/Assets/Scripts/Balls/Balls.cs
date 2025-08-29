using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Utilities.Tweenables.Primitives;

public class Balls : SecondaryManager
{
    public GameObject ballPrefab; // Reference to the prefab to instantiate
    public bool activateGravity = true; // Boolean to control gravity activation
    [Range(0, 20)]
    public int ballArraySize = 10;
    private TennisBall[] balls;
    private int currentBallIndex = 0;
    private List<float> spawnTimes = new List<float>();
    private List<float> toRemove = new List<float>();
    public float NextBallSpawnTime
    {
        get
        {
            if (spawnTimes.Count > 0)
            {
                return spawnTimes.Min();
            }
            else
            {
                return -1.0f;
            }
        }
    }
    protected override void Start2()
    {
        balls = new TennisBall[ballArraySize];
        for (int i = 0; i < ballArraySize; i++)
        {
            // Instantiate the ball prefab at the spawn position
            GameObject newBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
            newBall.transform.SetParent(transform);
            newBall.SetActive(false);
            newBall.name += " " + i.ToString();
            TennisBall tennisBall = new TennisBall(newBall);
            balls[i] = tennisBall;
        }
    }
    private void Update()
    {
        // Check for user input to spawn a ball
        if (Input.GetKeyDown(KeyCode.A))
        {
            //SpawnBall(GameObject.Find("BallSpawnerPosition").transform.position);
            sceneData.currentBall.ball.GetComponent<BallCollisionHandling>().NextThrow();
        }
        if(Input.GetKeyDown(KeyCode.B)){
            FindAnyObjectByType<ExperimentManager>().NextThrow();
        }
        if (spawnTimes.Count > 0)
        {
            foreach (float item in spawnTimes)
            {
                if (Time.time >= item)
                {
                    SpawnBall(GameObject.Find("BallSpawnerPosition").transform.position);
                    toRemove.Add(item);
                }
            }
            foreach (float item in toRemove)
            {
                spawnTimes.Remove(item);
            }
            toRemove.Clear();
        }
    }

    public void SpawnBallWithDelay(float delay)
    {
        spawnTimes.Add(Time.time + delay);
    }

    public void SpawnBall(Vector3 spawnPosition)
    {
        float timeToLive = sceneData.ballLifespan;
        balls[currentBallIndex].firstCollided = false;
        balls[currentBallIndex].ball.GetComponent<BallCollisionHandling>().timeToLive = timeToLive;
        balls[currentBallIndex].ball.transform.position = spawnPosition;
        balls[currentBallIndex].ball.transform.localScale = Vector3.one * sceneData.currentScaleGravityPair.scale;
        balls[currentBallIndex].ball.SetActive(true);
        balls[currentBallIndex].ball.name = "New";
        sceneData.currentBall = balls[currentBallIndex];
        Debug.Log(balls[currentBallIndex].ball.name + " was just assigned");
        Rigidbody rb = balls[currentBallIndex].ball.GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        sceneData.ballInTheFloor = false;

        currentBallIndex += 1;
        currentBallIndex %= ballArraySize;
    }

}

