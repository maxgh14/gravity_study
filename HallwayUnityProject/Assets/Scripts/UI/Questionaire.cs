using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
public class Questionaire : SecondaryManager
{
    [SerializeField]
    private GameObject A_unselected;
    [SerializeField]
    private GameObject B_unselected;
    [SerializeField]
    private GameObject A_selected;
    [SerializeField]
    private GameObject B_selected;
    [SerializeField]
    private GameObject nextButton;
    [SerializeField]
    private GameObject nextButtonCollider;
    public Color selectedColor;
    public string selection;
    public List<GameObject> colliders;
    public Dictionary<GameObject, Vector3> origPositions = new();
    protected override void Start2()
    {
        foreach (GameObject c in colliders)
        {
            origPositions.Add(c, (c.transform.position - nextButton.transform.position) / sceneData.currentScaleGravityPair.scale);
        }
    }

    void Update()
    {
    }

    public void ResetValues()
    {
        selection = "";
        A_unselected.SetActive(true);
        B_unselected.SetActive(true);
        A_selected.SetActive(false);
        B_selected.SetActive(false);
        nextButton.SetActive(false);
        nextButtonCollider.SetActive(false);
    }

    public void ResetPositions()
    {
        foreach (GameObject c in origPositions.Keys)
        {
            c.transform.position = nextButton.transform.position + (origPositions[c] * sceneData.currentScaleGravityPair.scale);
        }
    }

    public void EnterSelect(string option)
    {
        if (option == "Y")
        {
            A_unselected.SetActive(false);
            B_unselected.SetActive(true);
            A_selected.SetActive(true);
            B_selected.SetActive(false);
        }
        else if (option == "N")
        {
            A_unselected.SetActive(true);
            B_unselected.SetActive(false);
            A_selected.SetActive(false);
            B_selected.SetActive(true);
        }
        nextButton.SetActive(true);
        nextButtonCollider.SetActive(true);
        selection = option;
    }
}
