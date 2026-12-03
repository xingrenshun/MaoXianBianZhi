using UnityEditor;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    [CustomEditor(typeof(ScrewColorHelper))]
    public class ScrewColorHelperEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector(); // Draw the default inspector

            ScrewColorHelper myScript = (ScrewColorHelper)target;

            // Add a button to the inspector
            if (GUILayout.Button("Debug Print Screw Count"))
            {
                myScript.DebugPrintScrewCount();
            }

            if (GUILayout.Button("Auto assign color"))
            {
                myScript.AutoRandomAssignColor();
            }
        }
    }
}