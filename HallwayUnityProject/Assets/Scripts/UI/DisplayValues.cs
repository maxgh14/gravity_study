using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine.UI;

public class ChangeTMPText : MonoBehaviour
{
    [SerializeField]
    private SceneData sceneData;
    [SerializeField]
    private TMP_Text scaleGravityPairs;
    [SerializeField]
    private TMP_Text questionaireChoices;
    [SerializeField]
    private TMP_Text collisionPositions;
    [SerializeField]
    private TMP_Text fpsData;
    void Start()
    {
    }
    void Update()
    {
        scaleGravityPairs.text = StringListToText(sceneData.scaleGravityPairs);
        questionaireChoices.text = StringListToText(sceneData.choices);
        collisionPositions.text = StringListToText(sceneData.collisions);
        if (sceneData.fpsList.Count > 0)
        {
            fpsData.text = "FPS data found";
        }
        else
        {
            fpsData.text = "No FPS data found";
        }
    }

    private string StringListToText(List<string> strings)
    {
        if (strings.Count <= 0)
        {
            return "No Elements";
        }
        else
        {
            string text = "";
            foreach (string item in strings)
            {
                text += item + "\n";
            }
            return text;
        }
    }

}
