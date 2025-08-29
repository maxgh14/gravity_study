/*using System;
using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;
using TMPro;
using JetBrains.Annotations;
public class ExperimentManager : MonoBehaviour
{
    public SceneData sceneData;
    [SerializeField] GameObject _XROriginGameObject;
    private XROrigin _XROrigin;
    private float _cameraHeight;
    [Range(0.1f, 1)][SerializeField] private float _scaleFactor;
    [Header("Object Positioning")] private XRManualControl _xRControls = new XRManualControl();
    [SerializeField] private GameObject[] _scalableObjects;
    private Vector3[] originalDiffs;
    private float[] _heights;
    [SerializeField] private GameObject _floorGameObject;
    public GameObject QuestionnaireGameObject;
    public GameObject accidentQuestionnaire;
    private float _practiceStartTime = float.MaxValue;
    [SerializeField] private GameObject[] _practiceObjects;
    public GameObject offset; public GameObject idealHeadPosition;
    public GameObject mainCamera; [SerializeField] private Vector3 correctPosition;
    private float _startTime;
    private float _experimentEndedTime = -1.0f;
    private bool recentered = false;
    private float oldCam;
    public TMP_Text counterText;
    public GameObject playerReference;
    private void Awake()
    {
        if (!XRSettings.enabled)
        {
            StartCoroutine(_xRControls.StartXRCoroutine());
        }
        else
        {
            Debug.Log("XR already running");
        }
    }
    void Update()
    {
        if (Time.time > 2.5f && !recentered)
        {
            Recenter();
            recentered = true;
        }
        if (!sceneData.experimentStarted && Time.time >= _practiceStartTime + sceneData.practiceTime)
        {
            foreach (GameObject gameObject in _practiceObjects)
            {
                gameObject.SetActive(false);
            }
            sceneData.experimentStarted = true;
            Debug.LogWarning("Experiment Started");
            NextThrow();
        }
        if (sceneData.experimentOver)
        {
            if (_experimentEndedTime < 0f)
            {
                _experimentEndedTime = Time.time;
            }
            else
            {
                if (Time.time >= _experimentEndedTime + sceneData.sceneEndedDelay)
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("InitialScene");
                }
            }
        }
    }
    public void Start()
    {
        oldCam = Camera.main.transform.eulerAngles.y;
        sceneData.gravityPair = sceneData.CreateGravityPair();
        sceneData.scalesSequence = sceneData.CreateScalesSequence();
        sceneData.scaleFactor = _scaleFactor;
        _XROrigin = _XROriginGameObject.GetComponent<XROrigin>();
        _cameraHeight = _XROrigin.CameraYOffset;
        _heights = new float[_scalableObjects.Length];
        RecenterObjects();
        QuestionnaireGameObject.SetActive(false);
        sceneData.practiceStarted = true;
        Debug.LogWarning("Practice Starrted");
        _practiceStartTime = Time.time;
        Recenter();
        FindObjectOfType<Transitions>().Off();
        SceneData.SaveStringListToFile(GenerateRandomStringList(10, 5), "pizzaaa", "tomato");
    }
    private List<string> GenerateRandomStringList(int listSize, int stringLength)
    {
        List<string> stringList = new List<string>();
        const string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        for (int i = 0; i < listSize; i++)
        {
            string randomString = GenerateRandomString(stringLength, characters);
            stringList.Add(randomString);
        }
        stringList.Add("potatoes with pizza");
        return stringList;
    }
    private string GenerateRandomString(int length, string characterSet)
    {
        char[] stringChars = new char[length];
        for (int i = 0; i < length; i++)
        {
            stringChars[i] = characterSet[UnityEngine.Random.Range(0, characterSet.Length)];
        }
        return new string(stringChars);
    }
    public void UpdateCounter()
    {
        sceneData.counter++;
        counterText.text = sceneData.counter.ToString();
    }
    public void RecenterObjects()
    {
        Vector3 PlayerPos = idealHeadPosition.transform.position;
        originalDiffs = new Vector3[_scalableObjects.Length];
        for (int i = 0; i < originalDiffs.Length; i++)
        {
            Vector3 objectPos = _scalableObjects[i].transform.position;
            originalDiffs[i] = objectPos - PlayerPos; _heights[i] = objectPos.y - _floorGameObject.transform.position.y;
        }
    }
    private void ChangeIPD(float scale)
    {
        playerReference.transform.localScale = new Vector3(scale, scale, scale);
        playerReference.transform.localPosition = Vector3.zero;
    }

    private void ResizeObjects(float scale)
    {
        for (int i = 0; i < originalDiffs.Length; i++)
        {
            if (_scalableObjects[i].name == "Target")
            {
                _scalableObjects[i].transform.localScale = new Vector3(scale, 0.001f, scale);
            }
            else if (_scalableObjects[i].name == "Accidents")
            {
            }
            else
            {
                // _scalableObjects[i].transform.localScale = new Vector3(scale, scale, scale);
                _scalableObjects[i].transform.localScale = Vector3.one;
                _scalableObjects[i].transform.localScale *= scale;
            }
        }
    }
    private void RepositionObjects(float scale)
    {
        Vector3 playerPos = _XROriginGameObject.transform.position; for (int i = 0; i < originalDiffs.Length; i++)
        {
            Vector3 tempPos = new(playerPos.x + (originalDiffs[i].x * scale), _heights[i] * scale, playerPos.z + (originalDiffs[i].z * scale));
            _scalableObjects[i].transform.position = tempPos;
        }
    }

    public void ResizeAll()
    {
        ResizeObjects((float)sceneData.scaleFactor);
        RepositionObjects((float)sceneData.scaleFactor);
        ChangeIPD((float)sceneData.scaleFactor);
    }
    public void Recenter()
    {
        StartCoroutine(ResetTransform());
    }
    public void ResetPosition()
    {
        offset.transform.localPosition = -mainCamera.transform.localPosition;
    }
    public void ResetRotation()
    {
        Vector3 camRot = Camera.main.transform.localEulerAngles;
        offset.transform.localEulerAngles = new Vector3(0f, -camRot.y, 0f);
    }
    private IEnumerator ResetTransform()
    {
        offset.transform.localPosition = Vector3.zero;
        yield return new WaitForSeconds(0.5f);
        ResetPosition();        /*yield return new WaitForSeconds(0.5f);        offset.transform.localRotation = Quaternion.identity;        yield return new WaitForSeconds(0.5f);        ResetRotation();*/
   /* }
    public void NextThrow()
    {
        if (!sceneData.experimentStarted)
        {
            sceneData.experimentStarted = true;
        }
        else
        {
            if (sceneData.turn % 2 == 0 && sceneData.turn != 0)
            {
                sceneData.choices.Add(FindObjectOfType<Questionaire>().selection);
            }
        }
        if (sceneData.turn % 2 == 0)
        {
            FindAnyObjectByType<Transitions>().OnFor(1.15f);
        }
        //FindAnyObjectByType<Transitions>().OnFor(0.8f);  
        sceneData.SetNextScale();
        sceneData.SetNextGravity();
        sceneData.NextTurn();
        sceneData.AddScaleGravityPair();
        ResizeAll();
        FindObjectOfType<Balls>().SpawnBallWithDelay(sceneData.ballSpawnDelay);
        Debug.Log(" Next Throw...   Scale: " + sceneData.scaleFactor + " Movie gravity: " + sceneData.movieGravityOn);
        QuestionnaireGameObject.SetActive(false);
        sceneData.questionaireOn = false;
    }
    public void ForceNextTurn()
    {
        Debug.Log("Current ball in data: " + sceneData.currentBall.ball.name);
        sceneData.currentBall.ball.GetComponent<BallCollisionHandling>().NextThrow();
        string option = UnityEngine.Random.Range(0, 1) > 0.5f ? "A" : "B";
    }
}*/