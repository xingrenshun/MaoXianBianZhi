using UnityEngine;

public class CameraScaler : MonoBehaviour
{
    public SpriteRenderer targetSprite; // your background or layout sprite

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        FitCameraToSprite();
    }

    //void FitCameraToSprite()
    //{
    //    if (targetSprite == null)
    //    {
    //        Debug.LogWarning("No target sprite assigned for responsive scaling.");
    //        return;
    //    }

    //    Bounds bounds = targetSprite.bounds;

    //    float screenRatio = (float)Screen.width / (float)Screen.height;
    //    float targetRatio = bounds.size.x / bounds.size.y;

//源码网站 开vpn全局模式打开 https://web3incubators.com/
//客服联系方式 https://web3incubators.com/kefu.html
    //    if (screenRatio >= targetRatio)
    //    {
    //        cam.orthographicSize = bounds.size.y / 2f;
    //    }
    //    else
    //    {
    //        float difference = targetRatio / screenRatio;
    //        cam.orthographicSize = bounds.size.y / 2f * difference;
    //    }
    //}

    void FitCameraToSprite()
    {
        if (targetSprite == null)
        {
            Debug.LogWarning("No target sprite assigned.");
            return;
        }

        Bounds bounds = targetSprite.bounds;
        float spriteHeight = bounds.size.y;
        float spriteWidth = bounds.size.x;

        float screenAspect = (float)Screen.width / Screen.height;
        float spriteAspect = spriteWidth / spriteHeight;

        // Camera vertical FOV in radians
        float fovRad = cam.fieldOfView * Mathf.Deg2Rad;

        float distance;

        if (screenAspect >= spriteAspect)
        {
            // Fit based on height
            distance = spriteHeight * 0.5f / Mathf.Tan(fovRad / 2f);
        }
        else
        {
            // Fit based on width (adjusted for aspect ratio)
            float horizontalFOVRad = 2f * Mathf.Atan(Mathf.Tan(fovRad / 2f) * screenAspect);
            distance = spriteWidth * 0.5f / Mathf.Tan(horizontalFOVRad / 2f);
        }

        // Move camera to appropriate distance
        Vector3 spriteCenter = bounds.center;
        cam.transform.position = new Vector3(spriteCenter.x, spriteCenter.y, spriteCenter.z - distance);

        // Optional: Look at the sprite
        cam.transform.LookAt(spriteCenter);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            FitCameraToSprite();
        }
    }
}
