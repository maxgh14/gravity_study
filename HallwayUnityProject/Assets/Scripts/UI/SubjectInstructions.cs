using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

public class SubjectInstructions : SecondaryManager
{
    [SerializeField]
    private SimpleHelvetica textObject;
    private Balls balls;
    private string _oldString = "seems unlikely";
    [TextArea(3, 22)]
    public string practiceInstructions;
    [TextArea(3, 22)]
    public string questionaireInstructions;
    [TextArea(3, 22)]
    public string expOverInstructions;
    [TextArea(3, 22)]
    public string throwBallInstructions;
    [TextArea(3, 22)]
    public string accidentInstructions;
    private string MainText
    {
        set
        {
            if (_oldString != value)
            {
                _oldString = value;
                textObject.Text = _oldString;
                textObject.GenerateText();
            }
        }
        get
        {
            return _oldString;
        }
    }
    protected override void Start2()
    {
        balls = FindObjectOfType<Balls>();
        MainText = "Potato with salmon";
    }

    void Update()
    {

        if (sceneData.practiceStarted && !sceneData.experimentStarted)
        {
            MainText = practiceInstructions;
        }
        if (sceneData.experimentStarted && !sceneData.questionaireOn && !sceneData.experimentOver && !sceneData.ballDropped)
        {
            float time = balls.NextBallSpawnTime;
            if (time - Time.time < 0)
            {
                MainText = throwBallInstructions;
            }
            else
            {
                string nextBallSpawnTime = (time - Time.time).ToString("0");
                MainText = string.Format("Ball coming in\n        {0}s", nextBallSpawnTime);
            }
        }
        if (sceneData.questionaireOn)
        {
            MainText = questionaireInstructions;
        }
        if (sceneData.ballDropped)
        {
            if (sceneData.replacingBall)
            {
                float time = balls.NextBallSpawnTime;
                string nextBallSpawnTime = (time - Time.time).ToString("0");
                if (time > 0)
                {
                    MainText = string.Format(" Replacement\nball coming in\n        {0}s", nextBallSpawnTime);
                }
                else
                {
                    MainText = "  Grab and  \nthrow the ball";
                }
            }
            else
            {
                MainText = accidentInstructions;
            }
        }
        if (sceneData.experimentOver)
        {
            MainText = expOverInstructions;
        }
    }
}
