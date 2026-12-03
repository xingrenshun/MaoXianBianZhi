using ScrewPuzzleTemplate;
using UnityEngine;
namespace MeshResolver
{
[RequireComponent(typeof(Renderer), typeof(LineRenderer))]
public class MeshDissolveWithLine : MonoBehaviour
{
    public enum DissolveDirection { Vertical, Horizontal }
    public DissolveDirection dissolveDirection = DissolveDirection.Vertical;

    [Header("Dissolve Settings")]
    public float fillSpeed = 1f;
    public float startFillAmount = -1f;
    public float dissolveThreshold = 1f;
    private float smoothness = 0.5f;

    [Header("Line Settings")]
    internal float lineSpeed = 50f;

    [Header("Rope Effect")]
    public float ropeAmplitude = 0.1f;
    public float ropeFrequency = 2f;
    internal float ropeWobbleSpeed = 45f;

    private const int RopeSegmentCount = 40;

    private float _fillAmount;
    private bool _shouldDisappear = false;
    private bool _hasDisappeared = false;
    private float _lineProgress = 0f;

    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private LineRenderer _line;

    public float linewidth = 0.030f;

    private static readonly int FillAmountID = Shader.PropertyToID("_FillAmount");
    private static readonly int SmoothnessID = Shader.PropertyToID("_Smoothness");
    private Screw screww;
    private float _ropeStartTime;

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

        screww = GetComponent<Screw>();
        _ropeStartTime = Time.timeSinceLevelLoad;
        _line.startWidth = linewidth;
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
            Debug.LogError("Object Rope Working");
        _shouldDisappear = true;
        Invoke(nameof(LineDelay), 0.1f);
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

    private void UpdateRopeLine()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (!meshFilter) return;

        Bounds localBounds = meshFilter.sharedMesh.bounds;
        float progress = Mathf.InverseLerp(startFillAmount, dissolveThreshold, _fillAmount);

        Vector3 localStart = Vector3.zero;
        switch (dissolveDirection)
        {
            case DissolveDirection.Vertical:
                float localY = Mathf.Lerp(localBounds.min.y, localBounds.max.y, progress);
                localStart = new Vector3(0, localY, 0);
                break;
            case DissolveDirection.Horizontal:
                float localX = Mathf.Lerp(localBounds.min.x, localBounds.max.x, progress);
                localStart = new Vector3(localX, 0, 0);
                break;
        }

        Vector3 worldStart = transform.TransformPoint(localStart);
        worldStart += Camera.main.transform.forward * -0.3f;

        Vector3 anchor = screww.targetPos; // anchor point = yarn ball
        Vector3 direction = worldStart - anchor;
        Vector3 forward = direction.normalized;

        Vector3 side = Vector3.Cross(forward, Vector3.up);
        if (side == Vector3.zero) side = Vector3.Cross(forward, Vector3.right);
        side.Normalize();

        float ropeTime = (Time.timeSinceLevelLoad - _ropeStartTime) * ropeWobbleSpeed;

        for (int i = 0; i < RopeSegmentCount; i++)
        {
            float t = i / (float)(RopeSegmentCount - 1);
            t = Mathf.Clamp01(t * _lineProgress);

            Vector3 point = Vector3.Lerp(anchor, worldStart, t);

            // First point (anchor) should not wobble
            if (i > 0)
            {
                float zigzag = Mathf.Sin(t * ropeFrequency * Mathf.PI + ropeTime);
                float dynamicAmplitude = ropeAmplitude * t; // grows away from anchor
                point += side * zigzag * dynamicAmplitude;
            }

            _line.SetPosition(i, point);
        }
    }
}
}
