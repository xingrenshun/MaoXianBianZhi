//using UnityEngine;
//using UnityEngine.UI;

//namespace ScrewPuzzleTemplate
//{
//    // this handles the zoom
//    public class ZoomController : MonoBehaviour
//    {
//        [SerializeField]
//        private Slider slider;
//        [SerializeField]
//        private float minCamFov = 40f;
//        [SerializeField]
//        private float maxCamFov = 80f;

//        private Camera mainCam;

//        private void Start()
//        {
//            mainCam = Camera.main;
//        }

//        public void OnSliderValueChange()
//        {
//            // slider 0 - 1
//            mainCam.fieldOfView = minCamFov + (1 - slider.value) * (maxCamFov - minCamFov);
//        }
//    }
//}
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzleTemplate
{
    // This handles zoom for Orthographic Camera
    public class ZoomController : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private float minOrthoSize = 3f;
        [SerializeField] private float maxOrthoSize = 10f;
        [SerializeField] private float initialOrthoSize = 6f; // Set your desired start size in inspector

        public Camera mainCam;

        private void Start()
        {
            mainCam = Camera.main;

            if (!mainCam.orthographic)
            {
                Debug.LogWarning("Main camera is not orthographic. ZoomController expects an orthographic camera.");
            }

            // Clamp initial size to valid range
            initialOrthoSize = Mathf.Clamp(initialOrthoSize, minOrthoSize, maxOrthoSize);
            mainCam.orthographicSize = initialOrthoSize;

            // Set slider value based on initialOrthoSize
            float normalizedValue = 1 - ((initialOrthoSize - minOrthoSize) / (maxOrthoSize - minOrthoSize));
            slider.SetValueWithoutNotify(normalizedValue); // avoid triggering value changed event

            OnSliderValueChange(); // Optional: update zoom (in case you want to enforce logic)
        }

        public void OnSliderValueChange()
        {
            // Slider value is expected to be from 0 to 1
            mainCam.orthographicSize = minOrthoSize + (1 - slider.value) * (maxOrthoSize - minOrthoSize);
        }

        public void resetview()
        {
            UserInteractions.instance.ResetRotation();
        }
    }
}

