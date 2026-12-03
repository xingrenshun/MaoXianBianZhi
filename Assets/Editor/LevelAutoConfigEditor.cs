using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Reflection;
using ScrewPuzzleTemplate;
using MeshResolver;

public class LevelAutoConfigEditor : EditorWindow
{
    private GameObject levelRoot;
    private ScrewColorHelper colorHelper;
    
    private float defaultDisAbove = 0.05f;
    private LayerMask obstacleMask;

    private Dictionary<MyColor, bool> colorToggleStates = new Dictionary<MyColor, bool>();
    private Vector2 scrollPos;

    [MenuItem("Tools/Level Editor - Pro Config")]
    public static void ShowWindow()
    {
        GetWindow<LevelAutoConfigEditor>("关卡高级配置器");
    }

    private void OnEnable()
    {
        TryFindHelper();
        obstacleMask = LayerMask.GetMask("Default");
        InitColorToggles();
    }

    private void TryFindHelper()
    {
        ScrewColorHelper[] helpers = Resources.FindObjectsOfTypeAll<ScrewColorHelper>();
        foreach (var h in helpers)
        {
            if (!EditorUtility.IsPersistent(h.transform.root.gameObject))
            {
                colorHelper = h;
                SyncTogglesFromHelper();
                return;
            }
        }
    }

    private void InitColorToggles()
    {
        foreach (MyColor color in System.Enum.GetValues(typeof(MyColor)))
        {
            if (!colorToggleStates.ContainsKey(color))
                colorToggleStates[color] = false;
        }
    }

    private void SyncTogglesFromHelper()
    {
        if (colorHelper == null || colorHelper.autoAssignColors == null) return;
        foreach (MyColor color in System.Enum.GetValues(typeof(MyColor)))
            colorToggleStates[color] = false;
        foreach (var color in colorHelper.autoAssignColors)
            colorToggleStates[color] = true;
    }

    private void OnGUI()
    {
        GUILayout.Label("1. 目标设置", EditorStyles.boldLabel);
        levelRoot = (GameObject)EditorGUILayout.ObjectField("Level 根物体", levelRoot, typeof(GameObject), true);
        
        if (colorHelper == null)
        {
            colorHelper = (ScrewColorHelper)EditorGUILayout.ObjectField("手动指定 Helper", colorHelper, typeof(ScrewColorHelper), true);
            if (colorHelper != null) SyncTogglesFromHelper();
        }

        GUILayout.Space(10);
        GUILayout.Label("2. 颜色池配置 (同步至 Helper)", EditorStyles.boldLabel);
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(120));
        EditorGUI.BeginChangeCheck();
        foreach (MyColor color in System.Enum.GetValues(typeof(MyColor)))
        {
            colorToggleStates[color] = EditorGUILayout.Toggle(color.ToString(), colorToggleStates[color]);
        }
        if (EditorGUI.EndChangeCheck() && colorHelper != null)
        {
            Undo.RecordObject(colorHelper, "Update Helper Colors");
            colorHelper.autoAssignColors.Clear();
            foreach (var kvp in colorToggleStates)
            {
                if (kvp.Value) colorHelper.autoAssignColors.Add(kvp.Key);
            }
            EditorUtility.SetDirty(colorHelper);
        }
        EditorGUILayout.EndScrollView();

        GUILayout.Space(10);
        GUILayout.Label("3. 物理与检测配置", EditorStyles.boldLabel);
        defaultDisAbove = EditorGUILayout.FloatField("探测距离 (Dis Above)", defaultDisAbove);
        obstacleMask = EditorGUILayoutLayerMaskField("障碍物层级 (Obstacle Mask)", obstacleMask);

        GUILayout.Space(20);
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("一键配置 (含材质 & 线条材质同步)", GUILayout.Height(40)))
        {
            if (levelRoot != null && colorHelper != null)
                ProcessLevelPro();
            else
                EditorUtility.DisplayDialog("错误", "请检查 Level 根物体或 Helper 是否有效！", "确定");
        }
    }

    private void ProcessLevelPro()
    {
        List<MyColor> palette = colorHelper.autoAssignColors; 
        if (palette == null || palette.Count == 0)
        {
            EditorUtility.DisplayDialog("错误", "请至少勾选一种可用颜色！", "确定");
            return;
        }

        List<GameObject> targetObjects = new List<GameObject>();
        foreach (Transform child in levelRoot.GetComponentsInChildren<Transform>(true))
        {
            if (child != levelRoot.transform && child.GetComponent<MeshFilter>() != null)
                targetObjects.Add(child.gameObject);
        }

        if (targetObjects.Count == 0) return;

        List<MyColor> colorPool = GenerateSmartColorPool(targetObjects.Count, palette);
        Undo.RecordObjects(targetObjects.ToArray(), "Pro Level Config");

        int holeLayer = LayerMask.NameToLayer("Hole");

        for (int i = 0; i < targetObjects.Count; i++)
        {
            GameObject obj = targetObjects[i];
            MyColor assignedColor = colorPool[i]; // 当前分配的颜色
            
            if (holeLayer != -1) obj.layer = holeLayer;
            try { obj.tag = "Screw"; } catch { }

            // 1. 创建子物体
            Transform emptyChild = obj.transform.Find("New Empty Child");
            if (emptyChild == null)
            {
                GameObject newGo = new GameObject("New Empty Child");
                newGo.transform.SetParent(obj.transform);
                newGo.transform.localPosition = Vector3.zero;
                newGo.transform.localRotation = Quaternion.identity;
                newGo.transform.localScale = Vector3.one;
            }

            CreatePathChild(obj.transform, "_pathA", new Vector3(0, 0.1f, 0));
            CreatePathChild(obj.transform, "_pathB", new Vector3(0, -0.1f, 0));

            // 2. 组件获取与配置
            MeshRenderer mr = obj.GetComponent<MeshRenderer>();
            MeshCollider mc = obj.GetComponent<MeshCollider>();
            if (mc == null) mc = obj.AddComponent<MeshCollider>();
            mc.convex = true;

            Screw screw = obj.GetComponent<Screw>();
            if (screw == null) screw = obj.AddComponent<Screw>();

            if (obj.GetComponent<TapTransparent>() == null) obj.AddComponent<TapTransparent>();
            
            MeshDissolveWithLine dissolve = obj.GetComponent<MeshDissolveWithLine>();
            if (dissolve == null) dissolve = obj.AddComponent<MeshDissolveWithLine>();

            //dissolve._pathA = obj.transform.Find("_pathA");
            //dissolve._pathB = obj.transform.Find("_pathB");

            // 3. 配置 LineRenderer 及其材质 (修正点)
            LineRenderer lr = obj.GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.startWidth = 0.03f; // 设置线宽
                lr.endWidth = 0.03f;
                lr.enabled = false;
                
                // 从 Helper 获取对应颜色的线条材质并分配
                Material lineMat = colorHelper.GetMappingMaterialLine(assignedColor); 
                if (lineMat != null)
                {
                    lr.sharedMaterial = lineMat; 
                }
            }

            // 4. 配置私有数据
            ConfigureScrewPrivateData(screw, mr, assignedColor);

            // 5. 同步物体材质
            if (mr != null)
            {
                Material targetMat = colorHelper.GetMappingMaterial(assignedColor);
                if (targetMat != null) mr.sharedMaterial = targetMat;
            }

            EditorUtility.SetDirty(obj);
        }

        Debug.Log($"配置完成：已为 {targetObjects.Count} 个对象同步了材质与线条材质。");
    }

    private void CreatePathChild(Transform parent, string name, Vector3 localPos)
    {
        if (parent.Find(name) == null)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.localPosition = localPos;
        }
    }

    private void ConfigureScrewPrivateData(Screw screw, MeshRenderer mr, MyColor color)
    {
        System.Type type = typeof(Screw);
        FieldInfo colorField = type.GetField("screwColor", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo rendererField = type.GetField("screwMeshRenderer", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo disField = type.GetField("disAbove", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo maskField = type.GetField("obstacleLayerMasks", BindingFlags.NonPublic | BindingFlags.Instance);

        if (colorField != null) colorField.SetValue(screw, color);
        if (rendererField != null) rendererField.SetValue(screw, mr);
        if (disField != null) disField.SetValue(screw, defaultDisAbove);
        if (maskField != null) maskField.SetValue(screw, (LayerMask)obstacleMask);
    }

    private List<MyColor> GenerateSmartColorPool(int count, List<MyColor> palette)
    {
        List<MyColor> pool = new List<MyColor>();
        int groups = count / 3;
        for (int i = 0; i < groups; i++)
        {
            MyColor c = palette[Random.Range(0, palette.Count)];
            for (int j = 0; j < 3; j++) pool.Add(c);
        }
        while (pool.Count < count) pool.Add(palette[Random.Range(0, palette.Count)]);
        for (int i = 0; i < pool.Count; i++)
        {
            MyColor temp = pool[i];
            int r = Random.Range(i, pool.Count);
            pool[i] = pool[r];
            pool[r] = temp;
        }
        return pool;
    }

    private LayerMask EditorGUILayoutLayerMaskField(string label, LayerMask layerMask)
    {
        List<string> layers = new List<string>();
        for (int i = 0; i < 32; i++)
        {
            string name = LayerMask.LayerToName(i);
            if (!string.IsNullOrEmpty(name)) layers.Add(name);
        }
        return EditorGUILayout.MaskField(label, layerMask, layers.ToArray());
    }
}