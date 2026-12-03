using UnityEditor;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    [CustomEditor(typeof(ValidationHelper))]
    public class ValidationHelperEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector(); // Draw the default inspector

            ValidationHelper myScript = (ValidationHelper)target;

            // Add a button to the inspector
            if (GUILayout.Button("Check validity"))
            {
                myScript.CheckValidation();
            }
        }
    }
}