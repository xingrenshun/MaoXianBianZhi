using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class AddChildUtility : EditorWindow
{
    [SerializeField] private List<GameObject> targetObjects = new List<GameObject>();
    [SerializeField] private string childName = "New Empty Child";

    [MenuItem("Tools/Add Empty Child To Objects")]
    public static void ShowWindow()
    {
        GetWindow<AddChildUtility>("Add Empty Child");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Assign GameObjects:", EditorStyles.boldLabel);

        SerializedObject so = new SerializedObject(this);
        SerializedProperty listProp = so.FindProperty("targetObjects");
        EditorGUILayout.PropertyField(listProp, true);
        so.ApplyModifiedProperties();

        childName = EditorGUILayout.TextField("Child Name", childName);

        if (GUILayout.Button("Add Empty Child"))
        {
            AddChildren();
        }
    }

    private void AddChildren()
    {
        if (targetObjects == null || targetObjects.Count == 0)
        {
            Debug.LogWarning("No GameObjects assigned!");
            return;
        }

        foreach (GameObject obj in targetObjects)
        {
            if (obj == null) continue;

            GameObject child = new GameObject(childName);
            Undo.RegisterCreatedObjectUndo(child, "Create Empty Child");
            Undo.SetTransformParent(child.transform, obj.transform, "Set Parent");

            child.transform.localPosition = Vector3.zero;
            child.transform.localRotation = Quaternion.identity;
            child.transform.localScale = Vector3.one;

            Debug.Log($"Added child '{child.name}' to {obj.name}");
        }
    }
}
