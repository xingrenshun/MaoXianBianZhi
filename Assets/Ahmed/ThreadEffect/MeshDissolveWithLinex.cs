using ScrewPuzzleTemplate;
using UnityEngine;

[RequireComponent(typeof(Renderer), typeof(LineRenderer))]
public class MeshDissolveWithLinex : MonoBehaviour
{
    public enum DissolveDirection { Vertical, Horizontal }
    public DissolveDirection dissolveDirection = DissolveDirection.Vertical;

    [Header("Dissolve Settings")]
    public float fillSpeed = 1f;
    public float startFillAmount = -1f;
    public float dissolveThreshold = 1f;
    private float smoothness = 0.5f;

    [Header("Line Settings")]
    public float lineSpeed = 10f;

    [Header("Rope Effect")]
    public float ropeAmplitude = 0.1f;
    public float ropeFrequency = 2f;
    public float ropeWobbleSpeed = 30f;

    public float linewidth = 0.030f;

    private const int RopeSegmentCount = 40;

    private float _fillAmount;
    private bool _shouldDisappear = false;
    private bool _hasDisappeared = false;
    private float _lineProgress = 0f;

    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private LineRenderer _line;

    private static readonly int FillAmountID = Shader.PropertyToID("_FillAmount");
    private static readonly int SmoothnessID = Shader.PropertyToID("_Smoothness");
    private float _ropeStartTime;

    // Your destination anchor component (same as before)
    private Screw _screw;

    // The two child transforms that define the sliding path
    public Transform _pathA; // child 0
    public Transform _pathB; // child 1

    [Header("Rope Path/Surface")]
    public float ropeOutOffset = 0.03f;     // pushes rope outward from mesh to prevent clipping
    public Transform wobbleNormalHint;      // optional: set this to a Transform whose forward is the mesh’s outward normal


    void Awake()
    {
        Application.targetFrameRate = 60;
    }

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _line = GetComponent<LineRenderer>();
        _propBlock = new MaterialPropertyBlock();
        _fillAmount = startFillAmount;

        _line.enabled = false;
        _line.positionCount = RopeSegmentCount;
        _line.startWidth = linewidth;
        _line.endWidth = linewidth;

        _ropeStartTime = Time.timeSinceLevelLoad;

        _screw = GetComponent<Screw>();

        // Auto-grab first two children as the path endpoints
        Transform childA = transform.Find("start_center");
        Transform childB = transform.Find("end_center");

        if (childA != null && childB != null)
        {
            _pathA = childA;
            _pathB = childB;
        }
        else
        {
            Debug.LogError("[MeshDissolveWithLine] Could not find children with the given names.");
        }
    }

    void Update()
    {
        if (_shouldDisappear && !_hasDisappeared)
        {
            _fillAmount += Time.deltaTime * fillSpeed;
            ApplyFillAmount(_fillAmount);

            _lineProgress += Time.deltaTime * lineSpeed;
            _lineProgress = Mathf.Clamp01(_lineProgress);

            UpdateRopeLine();

            if (_fillAmount >= dissolveThreshold)
            {
                _hasDisappeared = true;
                _line.enabled = false;
                gameObject.SetActive(false);
            }
        }
    }

    public void OnObjectClick()
    {
        if (_hasDisappeared || _shouldDisappear) return;

        _shouldDisappear = true;
        Invoke(nameof(LineDelay), 0.2f);
    }

    private void LineDelay()
    {
        _line.enabled = true;
        _lineProgress = 0f;
    }

    private void ApplyFillAmount(float value)
    {
        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat(FillAmountID, value);
        _propBlock.SetFloat(SmoothnessID, smoothness);
        _renderer.SetPropertyBlock(_propBlock);
    }

    //private void UpdateRopeLine()
    //{
    //    if (_pathA == null || _pathB == null)
    //    {
    //        for (int i = 0; i < RopeSegmentCount; i++)
    //            _line.SetPosition(i, transform.position);
    //        return;
    //    }

    //    // --- Anchor stays the destination point (as before) ---
    //    Vector3 anchor = _screw != null ? _screw.targetPos : transform.position;

    //    // --- Choose bottom->top (vertical) or left->right (horizontal) between children ---
    //    Vector3 a = _pathA.position;
    //    Vector3 b = _pathB.position;

    //    Vector3 from, to;
    //    if (dissolveDirection == DissolveDirection.Vertical)
    //    {
    //        // bottom (lower Y) to top (higher Y)
    //        if (a.y <= b.y) { from = a; to = b; }
    //        else { from = b; to = a; }
    //    }
    //    else // Horizontal
    //    {
    //        // left (lower X) to right (higher X)
    //        if (a.x <= b.x) { from = a; to = b; }
    //        else { from = b; to = a; }
    //    }

    //    // Progress along the child segment comes from dissolve amount (same mapping you used before)
    //    float pathT = Mathf.InverseLerp(startFillAmount, dissolveThreshold, _fillAmount);
    //    pathT = Mathf.Clamp01(pathT);
    //    Vector3 movingEnd = Vector3.Lerp(from, to, pathT); // sliding tip on the child-defined rail

    //    // Build rope from anchor (destination) to moving end (sliding tip)
    //    Vector3 dir = movingEnd - anchor;
    //    float dist = dir.magnitude;
    //    if (dist <= 1e-5f)
    //    {
    //        for (int i = 0; i < RopeSegmentCount; i++)
    //            _line.SetPosition(i, anchor);
    //        return;
    //    }

    //    Vector3 forward = dir.normalized;

    //    // Stable side vector for wobble
    //    Vector3 side = Vector3.Cross(forward, Vector3.up);
    //    if (side.sqrMagnitude < 1e-6f) side = Vector3.Cross(forward, Vector3.right);
    //    side.Normalize();

    //    float ropeTime = (Time.timeSinceLevelLoad - _ropeStartTime) * ropeWobbleSpeed;

    //    for (int i = 0; i < RopeSegmentCount; i++)
    //    {
    //        float t = i / (float)(RopeSegmentCount - 1);

    //        // Reveal the rope along its length (keeps your "growing" effect)
    //        t = Mathf.Clamp01(t * _lineProgress);

    //        Vector3 point = Vector3.Lerp(anchor, movingEnd, t);

    //        // Keep the anchor point fixed (no wobble), wobble increases away from anchor
    //        if (i > 0)
    //        {
    //            float zigzag = Mathf.Sin(t * ropeFrequency * Mathf.PI + ropeTime);
    //            float dynamicAmplitude = ropeAmplitude * t;
    //            point += side * zigzag * dynamicAmplitude;
    //        }

    //        _line.SetPosition(i, point);
    //    }
    //}

    private void UpdateRopeLine()
    {
        if (transform.childCount < 2)
        {
            for (int i = 0; i < RopeSegmentCount; i++)
                _line.SetPosition(i, transform.position);
            return;
        }

        // --- anchor = destination point (fixed) ---
        Vector3 anchor = _screw != null ? _screw.targetPos : transform.position;

        // --- rail between first two children ---
        Transform c0 = transform.GetChild(0);
        Transform c1 = transform.GetChild(1);
        Vector3 a = c0.position;
        Vector3 b = c1.position;

        // order by axis so we go bottom->top (Vertical) or left->right (Horizontal)
        Vector3 from, to;
        if (dissolveDirection == DissolveDirection.Vertical)
            (from, to) = a.y <= b.y ? (a, b) : (b, a);
        else
            (from, to) = a.x <= b.x ? (a, b) : (b, a);

        // progress along the rail driven by dissolve
        float pathT = Mathf.InverseLerp(startFillAmount, dissolveThreshold, _fillAmount);
        pathT = Mathf.Clamp01(pathT);
        Vector3 tip = Vector3.Lerp(from, to, pathT);   // moving end on the rail

        // rail direction (stable)
        Vector3 railDir = (to - from).normalized;
        if (railDir.sqrMagnitude < 1e-6f) railDir = Vector3.up;

        // outward direction away from mesh (stable)
        Vector3 outward;
        if (wobbleNormalHint != null)
            outward = wobbleNormalHint.forward;
        else
        {
            // default: push away from the renderer bounds center
            Vector3 center = _renderer.bounds.center;
            outward = (tip - center).normalized;
            if (outward.sqrMagnitude < 1e-6f)
                outward = (Camera.main ? Camera.main.transform.forward : transform.forward);
        }

        // wobble axis = perpendicular to rail & outward
        Vector3 side = Vector3.Cross(railDir, outward);
        if (side.sqrMagnitude < 1e-6f) side = Vector3.Cross(railDir, Vector3.up);
        side.Normalize();

        // Ensure outward is normalized too
        outward = outward.normalized;

        // time for wobble
        float ropeTime = (Time.timeSinceLevelLoad - _ropeStartTime) * ropeWobbleSpeed;

        // Build rope from anchor -> tip, with outward offset so it rides on top of the mesh
        for (int i = 0; i < RopeSegmentCount; i++)
        {
            float t = i / (float)(RopeSegmentCount - 1);
            t = Mathf.Clamp01(t * _lineProgress);  // reveal/grow along length

            Vector3 point = Vector3.Lerp(anchor, tip, t);

            // small constant push outward to avoid clipping into the mesh
            point += outward * ropeOutOffset;

            if (i > 0)
            {
                float zigzag = Mathf.Sin(t * ropeFrequency * Mathf.PI + ropeTime);
                float dynamicAmplitude = ropeAmplitude * t; // grow away from anchor
                point += side * zigzag * dynamicAmplitude;
            }

            _line.SetPosition(i, point);
        }
    }


}
