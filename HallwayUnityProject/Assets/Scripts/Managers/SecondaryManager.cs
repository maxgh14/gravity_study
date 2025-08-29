using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SecondaryManager : MonoBehaviour
{
    private protected SceneData sceneData;
    void Start()
    {
        sceneData = FindObjectOfType<ExperimentManager>().sceneData;
        Start2();
    }

    protected abstract void Start2();
}
