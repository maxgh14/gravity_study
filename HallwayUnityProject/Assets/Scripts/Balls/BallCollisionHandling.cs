using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BallCollisionHandling : SecondaryManager
{
    private ExperimentManager experimentManager;
    Rigidbody rb;
    public float timeToLive = 0.0f;
    private float collisionTime = 0.0f;
    private bool hitTarget;
    private float distance;
    private float collisionAngle = -1f;
    private Vector3 pos;
    protected override void Start2()
    {
        rb = GetComponent<Rigidbody>();
        experimentManager = FindObjectOfType<ExperimentManager>();
    }

    void Update()
    {
        if (Time.time > timeToLive + collisionTime && gameObject.name == "Collided")
        {
            gameObject.SetActive(false);
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (!sceneData.currentBall.firstCollided)
        {
            if (collision.collider.gameObject.layer != 9) { sceneData.currentBall.firstCollided = true; }
            bool nextThrow = false;
            sceneData.replacingBall = false;
            if (collision.collider.name == "Accidents")
            {
                sceneData.ballDropped = true;
                sceneData.currentBall.ball.SetActive(false);
                gameObject.SetActive(false);
                experimentManager.accidentQuestionnaire.SetActive(true);
                nextThrow = false;
            }
            else
            {
                FindAnyObjectByType<ExperimentManager>().UpdateCounter();
                sceneData.ballDropped = false;
                nextThrow = collision.collider.transform.name == "ColliderFloor" || collision.collider.transform.name == "Target";
            }
            collisionTime = Time.time;
            pos = transform.position;
            hitTarget = collision.collider.transform.name == "Target";
            distance = Vector3.Distance(collision.transform.position, GameObject.Find("TargetCenter").transform.position);
            collisionAngle = -1f;
            if (collision.contacts.Length > 0)
            {
                Vector3 collisionNormal = collision.contacts[0].normal;
                collisionAngle = Vector3.Angle(Vector3.up, collisionNormal);
            }
            if (nextThrow)
            {
                NextThrow();
            }
            if (collision.collider.gameObject.layer != 9) gameObject.SetActive(false);
        }
    }

    public void NextThrow()
    {
        if (gameObject.name == "New")
        {
            gameObject.name = "Collided";
            sceneData.ballInTheFloor = true;
            experimentManager.QuestionnaireGameObject.SetActive(true);
            sceneData.questionaireOn = true;
            FindObjectOfType<Questionaire>().ResetValues();
            sceneData.collisions.Add(string.Format("{0},{1:F2},{2:F5},{3:F5},{4:F5}", hitTarget, distance, pos.x, pos.y, pos.z));
        }
    }

    public void ActivateGravity(bool active)
    {
        GetComponent<Rigidbody>().useGravity = active;
    }

}
