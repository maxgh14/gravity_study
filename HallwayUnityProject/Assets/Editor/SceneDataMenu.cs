using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SceneData))]
public class SceneDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Reference to the target SceneData object
        SceneData sceneData = (SceneData)target;

        // Display default inspector GUI
        DrawDefaultInspector();

        // Button to perform action
        if (GUILayout.Button("Reset Variables"))
        {
            sceneData.ResetValues();
        }
    }
}
