using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public SceneData sceneData;
    public TMP_InputField inputField;
    public Button startButton;
    public Button endButton;
    void Start()
    {
        inputField.text = sceneData.subjectNumber;
        inputField.onEndEdit.AddListener(SetSubjectNumber);
    }

    void Update()
    {
        startButton.interactable = inputField.text != "";
        endButton.interactable = inputField.text != "";
    }

    public void GoToExperiment()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("ExperimentScene");
    }

    public void SetSubjectNumber(string newValue)
    {
        Debug.Log(newValue);
        sceneData.subjectNumber = newValue;
    }

    public void SaveDataToFiles()
    {
        sceneData.protocolEnded = true;
        sceneData.SaveDataToFiles(inputField.text);
    }

    public void ResetValues(){
        sceneData.ResetValues();
    }

    public void QuitApp(){
        Application.Quit();
        Debug.Log("Experiment ended");
    }
}
