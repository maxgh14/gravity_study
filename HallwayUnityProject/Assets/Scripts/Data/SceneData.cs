using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

[CreateAssetMenu(fileName = "NewSceneData", menuName = "Variables/Scene")]
public class SceneData : ScriptableObject
{
    [Header("Scene Properties")]
    public float[] scales;
    public Vector3 normalGravity;
    public Vector3 movieGravity;
    public float practiceTime;
    public float ballLifespan;
    public float ballSpawnDelay;
    public float sceneEndedDelay;
    public int trialsPerScale;
    public bool rightHanded;
    [Header("Data Recording")]
    public float recordingInterval;
    public float screenUpdateInterval;
    [Header("Scene Variables")]
    public string subjectNumber;
    public bool movieGravityOn;
    public int turn;
    public bool ballInTheFloor = false;
    public float startTime;
    public ScaleGravityPair currentScaleGravityPair;
    public TennisBall currentBall;
    public List<int> pickedNumbers = new();
    public List<string> choices = new();
    public List<string> collisions = new();
    public List<string> scaleGravityPairs = new();
    public List<string> fpsList = new();
    public List<ScaleGravityPair> scalesSequence = new();
    [Header("Experiment Phases")]
    public bool experimentOver = false;
    public bool experimentStarted = false;
    public bool practiceStarted = false;
    public bool questionaireOn = false;
    public bool protocolEnded = false;
    public bool ballDropped = false;
    public bool replacingBall = false;
    public int counter = 0;
    public void ResetValues()
    {
        Debug.Log("Data wiped");
        currentBall = null;
        rightHanded = true;
        subjectNumber = "";
        turn = 0;
        counter = 0;
        startTime = 0.0f;
        ballInTheFloor = false;
        experimentOver = false;
        experimentStarted = false;
        practiceStarted = false;
        questionaireOn = false;
        protocolEnded = false;
        ballDropped = false;
        choices.Clear();
        collisions.Clear();
        pickedNumbers.Clear();
        scaleGravityPairs.Clear();
        fpsList.Clear();
        scalesSequence = InitSequence();
        currentScaleGravityPair = new ScaleGravityPair(1f, false);
    }

    public void SetNextScaleGravity()
    {
        if (pickedNumbers.Count < scalesSequence.Count)
        {
            int randomIndex = Random.Range(0, scalesSequence.Count);
            while (pickedNumbers.Contains(randomIndex))
            {
                randomIndex = Random.Range(0, scalesSequence.Count);
            }
            pickedNumbers.Add(randomIndex);
            currentScaleGravityPair = scalesSequence[randomIndex];
        }
        else
        {
            Debug.LogWarning("No new scales left");
            experimentOver = true;
            currentScaleGravityPair = new ScaleGravityPair(1f, false);
        }
        Physics.gravity = currentScaleGravityPair.gravity ? movieGravity : normalGravity;
    }

    public void NextTurn()
    {
        turn++;
        if (turn > 2)
        {
            turn = 1;
        }
    }

    public void AddScaleGravityPair()
    {
        scaleGravityPairs.Add(currentScaleGravityPair.scale + "," + Physics.gravity.y);
    }

    public void SaveDataToFiles(string subjectNumber)
    {
        SaveStringListToFile(choices, "Answers.txt", subjectNumber);
        SaveStringListToFile(scaleGravityPairs, "Sequence.txt", subjectNumber);
        SaveStringListToFile(collisions, "CollisionCoordinates.txt", subjectNumber);
        SaveStringListToFile(fpsList, "FPS.txt", subjectNumber);
    }

    public static void SaveStringListToFile(List<string> stringList, string fileName, string newFolderName)
    {
        // Use persistentDataPath for a writable location in builds
        string directory = Path.Combine(Application.persistentDataPath, "ExperimentData", newFolderName);

        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string filePath = Path.Combine(directory, fileName);
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (string str in stringList)
            {
                writer.WriteLine(str);
            }
        }

        Debug.Log("String list saved to file: " + filePath);
    }

    public List<ScaleGravityPair> InitSequence()
    {
        List<ScaleGravityPair> gravityScales = new();
        for (int i = 0; i < trialsPerScale / 2; i++)
        {
            for (int e = 0; e < scales.Length; e++)
            {
                gravityScales.Add(new ScaleGravityPair(scales[e], true));
                gravityScales.Add(new ScaleGravityPair(scales[e], false));
            }
        }
        return Shuffle(gravityScales);
    }

    public static List<T> Shuffle<T>(List<T> list)
    {
        List<T> shuffledList = new List<T>(list);

        System.Random rng = new System.Random();

        for (int i = shuffledList.Count - 1; i > 0; i--)
        {
            int randomIndex = rng.Next(i + 1);
            T temp = shuffledList[i];
            shuffledList[i] = shuffledList[randomIndex];
            shuffledList[randomIndex] = temp;
        }

        return shuffledList;
    }

    public struct ScaleGravityPair
    {
        public float scale;
        public bool gravity;
        public ScaleGravityPair(float scale, bool gravity)
        {
            this.scale = scale;
            this.gravity = gravity;
        }
    }

    public void SetHand(bool rightHanded){
        this.rightHanded = rightHanded;
    }

}
