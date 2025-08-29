using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerButtons : SecondaryManager
{
    [Header("Left Hand Input Actions")]
    public InputActionProperty leftTriggerAction;  // X button

    [Header("Right Hand Input Actions")]
    public InputActionProperty rightTriggerAction;  // A button
    private Questionaire questionaire;

    protected override void Start2()
    {
        questionaire = FindAnyObjectByType<Questionaire>();
    }

    private void Update()
    {
        float leftTriggerValue = leftTriggerAction.action.ReadValue<float>();
        float rightTriggerValue = rightTriggerAction.action.ReadValue<float>();

        if (leftTriggerValue > 0.9f)
        {
            OnLeftPressed();
        }
        if (rightTriggerValue > 0.9f)
        {
            OnRightPressed();
        }
    }

    private void OnLeftPressed()
    {
        if (sceneData.questionaireOn)
        {
            Select("Y");
        }
    }

    private void OnRightPressed()
    {
        if (sceneData.questionaireOn)
        {
            Select("N");
        }
    }

    private void Select(string option)
    {
        FindAnyObjectByType<Questionaire>().EnterSelect(option);
        StartCoroutine(SkipAfter(0.2f));
    }

    private IEnumerator SkipAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        FindAnyObjectByType<ExperimentManager>().NextThrow();
    }
}
