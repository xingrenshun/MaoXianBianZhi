using UnityEngine;

public class AutoIdleRotator : MonoBehaviour
{
    [Header("Manual Rotation Settings")]
    [Tooltip("Speed of manual drag rotation")]
    public float manualRotationSpeed = 1f;

    [Tooltip("Touch input multiplier (useful for mobile)")]
    public float mobileFactor = 0.2f;

    [Header("Auto Rotation Settings")]
    [Tooltip("Seconds of inactivity before auto-rotation starts")]
    public float idleDelay = 5f;

    [Tooltip("Speed of automatic rotation (degrees/second)")]
    public float autoRotationSpeed = 20f;

    [Tooltip("Axis for auto-rotation (e.g. 1,0,0 for X-axis)")]
    public Vector3 autoRotationAxis = Vector3.right;

    private float inactivityTimer = 0f;
    private bool isDragging = false;
    private bool isAutoRotating = false;
    private Vector2 lastInputPosition;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
    private void Update()
    {
        bool userActiveThisFrame = false;

        // ---- Touch Input ----
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            userActiveThisFrame = true;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    isDragging = true;
                    lastInputPosition = touch.position;
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        Vector2 delta = touch.position - lastInputPosition;
                        RotateManually(delta * mobileFactor);
                        lastInputPosition = touch.position;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
        // ---- Mouse Input ----
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                userActiveThisFrame = true;
                isDragging = true;
                lastInputPosition = Input.mousePosition;
            }
            else if (Input.GetMouseButton(0))
            {
                userActiveThisFrame = true;
                if (isDragging)
                {
                    Vector2 delta = (Vector2)Input.mousePosition - lastInputPosition;
                    RotateManually(delta);
                    lastInputPosition = Input.mousePosition;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                userActiveThisFrame = true;
                isDragging = false;
            }
        }

        // ---- Inactivity & Auto-Rotate Logic ----
        if (userActiveThisFrame)
        {
            inactivityTimer = 0f;
            isAutoRotating = false;
        }
        else
        {
            inactivityTimer += Time.deltaTime;
            if (inactivityTimer >= idleDelay)
            {
                isAutoRotating = true;
            }
        }

        if (isAutoRotating)
        {
            transform.Rotate(autoRotationAxis.normalized * autoRotationSpeed * Time.deltaTime, Space.World);
        }
    }

    private void RotateManually(Vector2 delta)
    {
        Vector3 rotation = new Vector3(
            -delta.y * manualRotationSpeed * Time.deltaTime,
            -delta.x * manualRotationSpeed * Time.deltaTime,
            0
        );

        transform.Rotate(rotation, Space.World);
    }
}
