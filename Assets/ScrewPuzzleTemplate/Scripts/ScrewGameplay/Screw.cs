using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEditor;

namespace ScrewPuzzleTemplate
{
    // add more colors if you need
    // then modify BoxColorHelper.cs and ScrewColorHelper.cs to support the new colors
    [System.Serializable]
    public enum MyColor
    {
        YELLOW,
        GREEN,
        RED,
        PURPLE,
        BLUE,
        GRAY,
        BROWN,
        ORANGE,
        PINK
    }

    // Important gameplay class.
    // This is attached to the screw wrapper in the model.
    public class Screw : MonoBehaviour
    {
        public EventHandler OnScrewRemoved;

        [SerializeField] private MyColor screwColor;
        [SerializeField] private MeshRenderer screwMeshRenderer;
        [SerializeField]
        [Tooltip("Distance above the screw to check for obstacles")]
        private float disAbove = 0.07f;
        [SerializeField]
        [Tooltip("The cooldown time before any screw can be removed again")]
        private float screwCooldown = 0.2f;   // you don't need to worry about it too much though, the system will prevent removal when it's doing important logic.
        [SerializeField]
        [Tooltip("Default layer should be fine. If you have other non-screw, non-UI layers, can add here also")]
        private LayerMask obstacleLayerMasks;

        private bool isAlive = true;
        private static float lastScrewTime;
        private Camera mainCamera;


        public LineRenderer mycurrentLineRenderer;


        public Vector3 targetPos;

        [SerializeField, Tooltip("Click to refresh screw visuals in the editor")]
        private bool refreshInInspector = false;


        private void Awake()
        {
            mainCamera = Camera.main;
        }

        public MyColor ScrewColor
        {
            get { return screwColor; }
            set
            {
                screwColor = value;
                UpdateColor();
#if UNITY_EDITOR
                // Mark the object as dirty so Unity saves the changes
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(this);
                    UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
                }
#endif
            }
        }
        private void OnValidate()
        {
            UpdateColor();

            // 🔹 Triggered by Inspector toggle
            if (refreshInInspector)
            {
                refreshInInspector = false; // reset so it acts like a button
                screwMeshRenderer = this.GetComponent<MeshRenderer>();

                UpdateColor();
                Debug.Log($"{name} screw refreshed manually in Inspector!");
            }
        }


        private void UpdateColor()
        {
            //if (!(transform.childCount > 0))
            //{
            //    return;
            //}
            //var child = transform.GetChild(0);
            //if (child != null)
            //{
                if (screwMeshRenderer != null)
                {
                    GameObject helper = GameObject.Find("Helper");
                    if (helper != null)
                    {
                        var screwColorHelper = helper.GetComponent<ScrewColorHelper>();
                        if (screwColorHelper != null)
                        {
                            Material newMat = screwColorHelper.GetMappingMaterial(screwColor);
                            if (newMat != null)
                            {
                                screwMeshRenderer.material = newMat;
                            }
                        }
                    }
                }

             mycurrentLineRenderer = this.GetComponent<LineRenderer>();

            // }
        }

        public bool CanRemove()
        {
            if (lastScrewTime + screwCooldown > Time.time)
                return false;

            if (ScrewGameManager.Instance.IsBlocking)
                return false;

            if (IsBlockedByObject())
                return false;

            return true;
        }

        public bool IsBlockedByObject()
        {
            Vector3 direction = transform.up.normalized;
            var startPos = transform.position;
            var endPos = startPos + direction * disAbove;
            if (Physics.CheckCapsule(startPos, endPos, 0.01f, obstacleLayerMasks))
            {
                return true; // Found a valid obstacle
            }

            return false;
        }

        public void RemoveScrew()
        {
            if (!isAlive)
                return;

            if (!ScrewGameManager.Instance.CanOperate())
                return;

            ScrewGameManager.Instance.IsBlocking = true;

            isAlive = false;
            lastScrewTime = Time.time;

            // inactivate the collider and the joint if exists
            var collider = GetComponent<BoxCollider>();
            Destroy(collider);
            var hingeJoint = GetComponent<HingeJoint>();
            if (hingeJoint != null)
                Destroy(hingeJoint);

            RectTransform holePos;
            Box box;
            FreeSpot freeSpot = null;
            box = ScrewGameManager.Instance.GetMatchingColorBox(screwColor);
            if (box != null)
            {
                holePos = box.GetHoleToFill();
                
                Debug.LogError("Going to Box");

            }
            else
            {
                freeSpot = ScrewGameManager.Instance.GetNextFreeSpot();
                holePos = freeSpot.GetComponent<RectTransform>();
                Debug.LogError("Going to Hole");

            }

            targetPos = UIToWorldPosition(holePos);
            this.GetComponent<MeshResolver.MeshDissolveWithLine>().OnObjectClick();

            // vibration and animation
            VibrationManager.Instance.VibrateOnScrewRemoved();
            StartCoroutine(AnimateScrewRemoval(holePos, box, freeSpot));
        }


        private IEnumerator AnimateScrewRemoval(RectTransform holePos, Box box, FreeSpot freeSpot)
        {
            DetachChildren();
            Transform screwTrans = transform.GetChild(0);
            Vector3 directionToCamera = Camera.main.transform.position - transform.position;
            Quaternion rot = Quaternion.LookRotation(Vector3.up, directionToCamera);
            Quaternion endRotation = Quaternion.Euler(rot.eulerAngles);

            // Initial values
            Vector3 startScale = screwTrans.localScale;
            Vector3 startPos = screwTrans.localPosition;
            Quaternion startRot = screwTrans.localRotation;
            //this.transform.parent = null;

            ScrewGameLevelManager.instance.PlayScrewOutSound();


            // Step 1: Pull out while rotating around Y axis
            //float duration1 = 0.2f;
            //float elapsedTime = 0f;
            //float pullDistance = 0.1f; // you can tweak this

            //while (elapsedTime < duration1)
            //{
            //    float progress = elapsedTime / duration1;
            //    float rotationAmount = -360f * progress;
            //    float pullOutFactor = EaseInCubic(progress);

            //    float newY = Mathf.Lerp(startPos.y, startPos.y + pullDistance, pullOutFactor);

            //    screwTrans.localRotation = Quaternion.Euler(0, rotationAmount, 0) * startRot;
            //    screwTrans.localPosition = new Vector3(startPos.x, newY, startPos.z);

            //    elapsedTime += Time.deltaTime;
            //    yield return null;
            //}


            // Step 1.5 + 2: Move to intermediate position and rotate toward screen at same time
            int randomIndex = UnityEngine.Random.Range(0, 3);
            //Vector3 intermediatePos = UserInteractions.instance.Positions[randomIndex].transform.position;

            Quaternion startWorldRot = screwTrans.rotation;

            //elapsedTime = 0f;
            //float durationMid = 0.2f;
            //Vector3 moveStart = screwTrans.position;

            //while (elapsedTime < durationMid)
            //{
            //    float t = elapsedTime / durationMid;
            //    float eased = EaseOutCubic(t);

            //    //screwTrans.position = Vector3.Lerp(moveStart, intermediatePos, eased);
            //    screwTrans.rotation = Quaternion.Slerp(startWorldRot, endRotation, eased);

            //    elapsedTime += Time.deltaTime;
            //    yield return null;
            //}

            ////screwTrans.position = intermediatePos;
            //screwTrans.rotation = endRotation;

            //// Step 3: Move to target hole position
            //elapsedTime = 0f;
            float duration3 = 0.4f;
            Vector3 targetPos = UIToWorldPosition(holePos);
            //Vector3 targetPos = holePos.transform.GetChild(0).transform.position;
            //Vector3 screwOffset = screwTrans.forward * 0.01f; // Tiny offset forward to prevent z-fighting
            //targetPos += screwOffset;
            targetPos.z += 0.15f;
            ScrewGameLevelManager.instance.PlayMovetoBoxSound();

            //Vector3 startMovePos = screwTrans.position;

            //while (elapsedTime < duration3)
            //{
            //    float progress = elapsedTime / duration3;
            //    float moveFactor = EaseOutCubic(progress);

            //    screwTrans.position = Vector3.Lerp(startMovePos, targetPos, moveFactor);
            //    elapsedTime += Time.deltaTime;
            //    yield return null;
            //}

            Quaternion startRot1 = screwTrans.localRotation;

            //float duration11 = 0.2f;
            //float elapsedTime1 = 0f;
            ////float pullDistance1 = 0.1f; // you can tweak this

            //while (elapsedTime1 < duration11)
            //{
            //    float progress = elapsedTime1 / duration11;
            //    float rotationAmount = 360f * progress;
            //    //float pullOutFactor = EaseInCubic(progress);

            //    //float newY = Mathf.Lerp(startPos.y, startPos.y + pullDistance1, pullOutFactor);

            //    screwTrans.localRotation = Quaternion.Euler(0, rotationAmount, 0) * startRot1;
            //    //screwTrans.localPosition = new Vector3(startPos.x, startPos.x, startPos.z);

            //    elapsedTime1 += Time.deltaTime;
            //    yield return null;
            //}

            // Step 4: Final spin in place
            //float durationSpin = 0.2f;
            //float spinElapsed = 0f;

            //while (spinElapsed < durationSpin)
            //{
            //    float progress = spinElapsed / durationSpin;
            //    float rotationAmount = 360f * progress;

            //    screwTrans.localRotation = Quaternion.Euler(0, rotationAmount, 0);
            //    spinElapsed += Time.deltaTime;
            //    yield return null;
            //}

            ///////////////////////

            //screwTrans.position = targetPos;
            //screwTrans.localRotation = Quaternion.identity;
            //ScrewGameLevelManager.instance.PlayBoxInSound();

            screwTrans.localScale = new Vector3(0.06f, 0.06f, 0.06f);
            // Final logic
            VibrationManager.Instance.VibrateOnScrewInserted();
            OnScrewRemoved?.Invoke(this, EventArgs.Empty);

            if (box != null)
            {
                box.AddScrew();
                box.ScrewsUnderBox.Add(this.gameObject);
                //transform.parent = box.transform;
            }
            else if (freeSpot != null)
            {
                freeSpot.AddScrew(screwColor);
                transform.parent = freeSpot.transform;
                freeSpot.ScrewsInFreeSpot.Add(this.gameObject);
            }
            else
            {
                Debug.LogError("No box or free spot found to add screw");
            }

            ScrewGameManager.Instance.IsBlocking = false;

            yield return null;
        }
        public void DetachChildren()
        {
            int childCount = transform.childCount;

            // Loop backwards for safe detachment
            for (int i = childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                Rigidbody rb = child.GetComponent<Rigidbody>();

                if (rb != null) // Only detach if Rigidbody exists
                {
                    child.SetParent(null);
                    rb.isKinematic = false; // Enable physics
                }
            }
        }

        private Vector3 GetIntermediatePosition()
        {
            if (UserInteractions.instance?.Positions != null && UserInteractions.instance.Positions.Length > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, UserInteractions.instance.Positions.Length);
                return UserInteractions.instance.Positions[randomIndex].transform.position;
            }
            return transform.position; // Fallback
        }

        private float EaseInCubic(float t)
        {
            return t * t * t;
        }

        private float EaseOutCubic(float t)
        {
            return 1 - Mathf.Pow(1 - t, 3);
        }

        /// <summary>
        /// Converts a UI(RectTransform) position to world space position
        /// </summary>
        /// <param name = "rectTransform" > The UI element's RectTransform</param>
        /// <param name = "canvas" > Optional Canvas Scaler component(for scaling considerations)</param>
        /// <returns>World space position</returns>
        //private Vector3 UIToWorldPosition(RectTransform rectTransform, Canvas canvas = null)
        //{
        //    // Get the UI element position in screen space
        //    Vector3 screenPosition = RectTransformUtility.WorldToScreenPoint(canvas ? canvas.worldCamera : null, rectTransform.position);

        //    // Calculate distance from camera (you can adjust this as needed)
        //    float distanceFromCamera = 10f;

        //    // Convert screen position to world position
        //    Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(
        //        screenPosition.x,
        //        screenPosition.y,
        //        distanceFromCamera
        //    ));

        //    return worldPosition;
        //}

        // Screw.cs
        private Vector3 UIToWorldPosition(RectTransform rectTransform, Canvas canvas = null)
        {
            if (rectTransform == null)
            {
                Debug.LogError("UIToWorldPosition: rectTransform is null.");
                return Vector3.zero;
            }

            if (canvas == null)
                canvas = ScrewGameManager.Instance.boxcanvas;

            if (canvas == null)
            {
                Debug.LogError("UIToWorldPosition: No parent Canvas found.");
                return rectTransform.position;
            }

            // World Space canvas: use transform directly
            if (canvas.renderMode == RenderMode.WorldSpace)
            {
                return rectTransform.position;
            }

            // Screen Space Overlay: camera can be null
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, rectTransform.position);
                if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    ScrewGameManager.Instance.CanvasTransform, screenPoint, null, out Vector3 worldPos))
                {
                    return worldPos;
                }
                Debug.LogWarning("UIToWorldPosition: Fallback for Overlay failed, returning rect position.");
                return rectTransform.position;
            }

            // Screen Space Camera
            Camera cam = canvas.worldCamera != null ? canvas.worldCamera : ScrewGameManager.Instance.GameMainCamera;
            if (cam == null)
            {
                Debug.LogError("UIToWorldPosition: No camera available for ScreenSpace-Camera canvas.");
                return rectTransform.position;
            }

            Vector3 screenPointCam = RectTransformUtility.WorldToScreenPoint(cam, rectTransform.position);
            float z = Vector3.Distance(cam.transform.position, rectTransform.position);
            return cam.ScreenToWorldPoint(new Vector3(screenPointCam.x, screenPointCam.y, z));
        }

    }
}