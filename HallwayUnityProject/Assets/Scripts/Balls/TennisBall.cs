using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TennisBall
{
    public GameObject ball;
    public bool firstCollided = false;
    public TennisBall(GameObject theActualBall)
    {
        ball = theActualBall;
    }
}
