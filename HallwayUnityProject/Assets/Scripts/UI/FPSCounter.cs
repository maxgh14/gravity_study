using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Utilities.Tweenables.Primitives;
public class FPSCounter : SecondaryManager
{
    private float timer = 0f;
    private int frameCount = 0;
    [SerializeField]
    private TMP_Text fpsDisplay;
    public bool recording = true;
    private float timer2 = 0f;
    protected override void Start2()
    {
        sceneData.startTime = Time.time;
    }

    void Update()
    {
        frameCount++;
        timer += Time.deltaTime;
        timer2 += Time.deltaTime;
        if (timer >= sceneData.recordingInterval)
        {
            float fps = frameCount / timer;
            string timeFpsPair = string.Format("{0},{1}", (Time.time - sceneData.startTime).ToString("F4"), fps.ToString("F4"));
            sceneData.fpsList.Add(timeFpsPair);
            timer = 0f;
            frameCount = 0;
        }
        if (timer2 >= sceneData.screenUpdateInterval)
        {
            timer2 = 0f;
            fpsDisplay.text = (1f / Time.deltaTime).ToString("F0");
        }
    }

    public void Home(){
        UnityEngine.SceneManagement.SceneManager.LoadScene("InitialScene");
    }
}
