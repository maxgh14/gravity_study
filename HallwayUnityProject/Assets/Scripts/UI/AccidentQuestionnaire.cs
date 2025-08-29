using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class AccidentQuestionnaire : SecondaryManager
{
    [SerializeField]
    private GameObject yesUnselected;
    [SerializeField]
    private GameObject noUnselected;
    [SerializeField]
    private GameObject yesSelected;
    [SerializeField]
    private GameObject noSelected;
    [SerializeField]
    private GameObject nextButton;
    [SerializeField]
    private GameObject nextButtonCollider;
    public bool selection = false;
    protected override void Start2()
    {
        ResetValues();
    }

    public void ResetValues()
    {
        yesUnselected.SetActive(true);
        noUnselected.SetActive(true);
        yesSelected.SetActive(false);
        noSelected.SetActive(false);
        nextButton.SetActive(false);
        nextButtonCollider.SetActive(false);
        selection = false;
    }

    public void EnterSelect(bool respawn)
    {
        selection = respawn;
        if (respawn)
        {
            yesUnselected.SetActive(false);
            noUnselected.SetActive(true);
            yesSelected.SetActive(true);
            noSelected.SetActive(false);
        }
        else
        {
            yesUnselected.SetActive(true);
            noUnselected.SetActive(false);
            yesSelected.SetActive(false);
            noSelected.SetActive(true);
        }
        nextButton.SetActive(true);
        nextButtonCollider.SetActive(true);
    }

    public void Next()
    {
        Debug.Log("Accident selection: " + selection);
        if (selection)
        {
            FindObjectOfType<Balls>().SpawnBallWithDelay(2.0f);
            sceneData.replacingBall = true;
        }
        else
        {
            sceneData.currentBall.ball.GetComponent<BallCollisionHandling>().NextThrow();
            sceneData.ballDropped = false;
        }
        gameObject.SetActive(false);
        ResetValues();
    }

    public void SimulateNext(){
        sceneData.ballDropped = false;
        gameObject.SetActive(false);
    }
}
