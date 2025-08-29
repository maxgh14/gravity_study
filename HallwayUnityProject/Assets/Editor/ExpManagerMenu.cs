using UnityEngine;
using UnityEditor;

// YourScript should be the name of the script you want to add the button to
[CustomEditor(typeof(ExperimentManager))]
public class ExpManagerMenu : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ExperimentManager script = (ExperimentManager)target;

        if (GUILayout.Button("Resize"))
        {
            script.ResizeAll();
        }

         if (GUILayout.Button("Recenter"))
        {
           // script.Recenter();
        }
    }
}
