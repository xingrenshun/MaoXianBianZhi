using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ScrewPuzzleTemplate
{
    // Important gameplay class. This defines a free spot, where any screw can be inserted
    public class FreeSpot : MonoBehaviour
    {
        [SerializeField]
        private Image holeImage;
        [SerializeField]
        private Canvas canvas;
        [SerializeField]
        private BoxColorHelper boxColorHelper;

        public bool IsFree { get; private set; } = true;

        public MyColor HoldingScrewColor { get; private set; }
        public List<GameObject> ScrewsInFreeSpot;

        public GameObject Knot;

        private void Start()
        {
            IsFree = true;
            UpdateVisual();
        }

        // add a screw to this free spot
        public void AddScrew(MyColor color)
        {
            if (!IsFree)
            {
                Debug.LogError("Trying to add screw to a non-free spot");
                return;
            }

            IsFree = false;
            HoldingScrewColor = color;
            UpdateVisual();
            ScrewGameManager.Instance.ScrewOut(color);
        }

        // remove the screw from this free spot to box
        public void RemoveScrew(Box box)
        {
            if (IsFree)
            {
                Debug.LogError("Trying to remove screw from a free spot");
                return;
            }

            IsFree = true;
            ScrewGameManager.Instance.IsFreeSpotRecycling = true;

            GameObject copy = Instantiate(gameObject, transform.position, transform.rotation, canvas.transform);
            Destroy(copy.GetComponent<FreeSpot>());
            var rect = copy.GetComponent<RectTransform>();
            UpdateVisual();

            StartCoroutine(MoveCopyToBox(rect, box, copy));
        }

        private IEnumerator MoveCopyToBox(RectTransform rect, Box box, GameObject copy)
        {
            Vector2 startPos = rect.position;
            Vector2 endPos = box.GetHoleToFill().position;
            float duration = 0.5f;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                // InOutQuad easing
                t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

                rect.position = Vector2.Lerp(startPos, endPos, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure we end at exact position
            rect.position = endPos;

            // Handle completion
            //foreach (var item in ScrewsInFreeSpot)
            //{
            //    Destroy(item);
            //}
            //ScrewsInFreeSpot.Clear();


            //Debug.LogError("Name is : "+rect.gameObject.name);

            //Destroy(copy);
            box.AddScrew(false);
            ScrewGameManager.Instance.IsFreeSpotRecycling = false;

            // Step 2: Move the real 3D screw from its current world position to the box hole (world-space position)

            //var screwObject = ScrewsInFreeSpot[0].gameObject;

            //// Step 1: Detach from UI parent (if any)
            //screwObject.transform.SetParent(null);

            //// Step 2: Get initial position
            //Vector3 startWorldPos = screwObject.transform.position;

            //// Step 3: Convert UI target to accurate world position
            //Vector3 targetWorldPos = UIToWorldPosition(box.GetHoleToFill());
            //targetWorldPos += Vector3.forward * 0.1f; // Optional: slight offset to prevent z-fighting

            //// Step 4: Animate movement with OutCubic easing
            //float durationn = 1.0f;
            //float elapsed = 0f;

            //while (elapsed < durationn)
            //{
            //    float t = elapsed / durationn;
            //    float easedT = EaseOutCubic(t);

            //    screwObject.transform.position = Vector3.Lerp(startWorldPos, targetWorldPos, easedT);

            //    elapsed += Time.deltaTime;
            //    yield return null;
            //}

            //// Step 5: Snap to exact final position
            //screwObject.transform.position = targetWorldPos;

            //// Step 6: Parent to box
            //screwObject.transform.SetParent(box.transform);
            foreach (var item in ScrewsInFreeSpot)
            {
                Destroy(item);
            }
            ScrewsInFreeSpot.Clear();
            GameObject ChildGoten = Knot.transform.GetChild(2).gameObject;
            ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(HoldingScrewColor);
            ChildGoten.SetActive(true);

            if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
            {
                knotShader.resetdata();
            }
            else
            {
                Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
            }

            // Optional: Notify or trigger event
            Debug.Log("Screw moved to box: " + box.name);

        }

        private float EaseInCubic(float t)
        {
            return t * t * t;
        }

        private float EaseOutCubic(float t)
        {
            return 1 - Mathf.Pow(1 - t, 3);
        }



        private Vector3 UIToWorldPosition(RectTransform uiElement, Canvas canvas = null)
        {
            if (canvas == null)
                canvas = uiElement.GetComponentInParent<Canvas>();

            if (canvas.renderMode != RenderMode.ScreenSpaceCamera)
            {
                Debug.LogError("UIToWorldPosition only works with Screen Space - Camera canvases.");
                return Vector3.zero;
            }

            Camera cam = canvas.worldCamera;

            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, uiElement.position);

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvas.GetComponent<RectTransform>(), screenPoint, cam, out Vector3 worldPos))
            {
                return worldPos;
            }

            Debug.LogError("Failed to convert RectTransform to world position.");
            return Vector3.zero;
        }

        // remove the screw from this free spot to the storage area (this happens when user clicks "clear")
        public RectTransform RemoveScrewToStorage(FreeSpotStorage storage)
        {
            if (IsFree)
            {
                Debug.LogError("Trying to remove screw from a free spot");
                return null;
            }

            IsFree = true;
            ScrewGameManager.Instance.IsFreeSpotRecycling = true;

            GameObject copy = Instantiate(gameObject, transform.position, transform.rotation, canvas.transform);
            Destroy(copy.GetComponent<FreeSpot>());
            var rect = copy.GetComponent<RectTransform>();
            UpdateVisual();

            // this is only the anim, the actual logic is in the caller side (DoClear)
            StartCoroutine(MoveRectToStorage(rect, storage, copy));

            return rect;
        }

        private IEnumerator MoveRectToStorage(RectTransform rect, FreeSpotStorage storage, GameObject copy)
        {
            Vector2 startPos = rect.position;
            Vector2 endPos = storage.gameObject.GetComponent<RectTransform>().position;
            float duration = 0.5f;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                // InOutQuad easing
                t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

                rect.position = Vector2.Lerp(startPos, endPos, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure we end at exact position
            rect.position = endPos;

            // Handle completion
            ScrewGameManager.Instance.IsFreeSpotRecycling = false;
            copy.SetActive(false);
            foreach (var item in ScrewsInFreeSpot)
            {
                Destroy(item);
            }
            ScrewsInFreeSpot.Clear();

        }

        private void UpdateVisual()
        {
            if (IsFree)
            {
                holeImage.sprite = boxColorHelper.GetEmptyScrewHoleSprite();
                Knot.SetActive(false);

            }
            else
            {
                //holeImage.sprite = boxColorHelper.GetScrewSprite(HoldingScrewColor);
                Knot.SetActive(true);

                GameObject ChildGoten = Knot.transform.GetChild(2).gameObject;
                ChildGoten.GetComponent<MeshRenderer>().material = boxColorHelper.GetMappingMaterialKnot(HoldingScrewColor);
                ChildGoten.SetActive(true);

                if (ChildGoten.TryGetComponent<KnotFillingShader>(out KnotFillingShader knotShader))
                {
                    knotShader.StartReveal();
                }
                else
                {
                    Debug.LogWarning($"KnotFillingShader not found on {ChildGoten.name}");
                }

            }
        }
    }
}