using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzleTemplate
{
    public class UserInteractions : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 1.0f;
        [SerializeField] [Tooltip("Multiply rotation speed for mobile devices.")] private float mobileFactor = 0.2f;

        [Header("Auto-Rotate Settings")]
        [SerializeField] private float idleDelay = 5f;
        [SerializeField] private float autoRotationSpeed = 20f;
        [SerializeField] private Vector3 autoRotationAxis = Vector3.up;

        [Header("Tap Detection")]
        [SerializeField] private float tapThreshold = 10f;

        public enum TapDetectionMode { Raycast, SphereCast, RaycastAll, OverlapSphere }
        [SerializeField] private TapDetectionMode detectionMode = TapDetectionMode.SphereCast;
        [SerializeField] [Tooltip("Used for SphereCast/OverlapSphere")] private float tapRadius = 0.2f;

        [Header("Inertia Settings")]
        [SerializeField]
        [Tooltip("How smoothly the rotation slows down. Higher = smoother, longer glide.")]
        private float inertiaSmoothness = 1500f;
        [SerializeField]
        [Tooltip("Limit maximum swipe velocity. Prevents crazy fast spins.")]
        private float maxInertia = 5000;

        private Vector2 lastTouchPosition;
        private Vector2 touchStartPos;
        private bool isDragging = false;
        private bool isTouchOnScrew = false;
        private float inactivityTimer = 0f;
        private bool isAutoRotating = false;

        private LayerMask interactionLayerMasks;
        private Vector2 currentVelocity; // inertia velocity

        public Material NormalMaterial, FadedMaterial;
        public GameObject[] Positions;
        public static UserInteractions instance;

        private Quaternion initialRotation;

        [Header("Color Over Lifetime Gradient")]
        public Gradient YellowGradient;
        public Gradient BlueGradient;
        public Gradient BrownGradient;
        public Gradient GreyGradient;
        public Gradient GreenGradient;
        public Gradient OrangeGradient;
        public Gradient PinkGradient;
        public Gradient PurpleGradient;
        public Gradient RedGradient;

        private void Start()
        {
            instance = this;
            interactionLayerMasks = ScrewGameManager.Instance.GetInteractionLayerMasks();
            initialRotation = transform.rotation;
        }

        private void Update()
        {
            bool userActiveThisFrame = false;

            // --- Touch Input ---
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                userActiveThisFrame = true;

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        touchStartPos = touch.position;
                        isTouchOnScrew = GetScrewUnderTouch(touch.position) != null;
                        if (!UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                        {
                            isDragging = true;
                            lastTouchPosition = touch.position;
                            currentVelocity = Vector2.zero;
                        }
                        break;

                    case TouchPhase.Moved:
                        if (isDragging)
                        {
                            Vector2 delta = touch.position - lastTouchPosition;
                            RotateObject(delta * mobileFactor);
                            currentVelocity = delta * mobileFactor / Time.deltaTime;
                            currentVelocity = Vector2.ClampMagnitude(currentVelocity, maxInertia);
                            lastTouchPosition = touch.position;
                        }
                        break;

                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        isDragging = false;
                        if (Vector2.Distance(touch.position, touchStartPos) < tapThreshold && isTouchOnScrew)
                        {
                            TryRemoveScrew(touch.position);
                        }
                        break;
                }
            }
            // --- Mouse Input ---
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    touchStartPos = Input.mousePosition;
                    isTouchOnScrew = GetScrewUnderTouch(Input.mousePosition) != null;

                    if (!UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                    {
                        isDragging = true;
                        lastTouchPosition = Input.mousePosition;
                        currentVelocity = Vector2.zero;
                    }
                }
                else if (Input.GetMouseButton(0) && isDragging)
                {
                    userActiveThisFrame = true;
                    Vector2 delta = (Vector2)Input.mousePosition - lastTouchPosition;
                    RotateObject(delta);
                    currentVelocity = delta / Time.deltaTime;
                    currentVelocity = Vector2.ClampMagnitude(currentVelocity, maxInertia);
                    lastTouchPosition = Input.mousePosition;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    isDragging = false;
                    if (Vector2.Distance((Vector2)Input.mousePosition, touchStartPos) < tapThreshold && isTouchOnScrew)
                    {
                        TryRemoveScrew(Input.mousePosition);
                    }
                }
            }

            // --- Inertia (when drag released) ---
            if (!isDragging && currentVelocity.magnitude > 0.01f)
            {
                RotateObject(currentVelocity * Time.deltaTime);
                currentVelocity = Vector2.Lerp(currentVelocity, Vector2.zero, Time.deltaTime * inertiaSmoothness);
            }

            // --- Inactivity & Auto-Rotation ---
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

        // --- Tap Detection Methods ---
        private Screw GetScrewUnderTouch(Vector3 inputPosition)
        {
            Ray ray = Camera.main.ScreenPointToRay(inputPosition);
            List<Screw> candidates = new List<Screw>();

            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.yellow, 1f);

            switch (detectionMode)
            {
                case TapDetectionMode.Raycast:
                    if (Physics.Raycast(ray, out RaycastHit hit1, 100f, interactionLayerMasks))
                    {
                        Debug.DrawLine(ray.origin, hit1.point, Color.green, 1f);
                        Screw screw = hit1.collider.GetComponent<Screw>();
                        if (screw != null) candidates.Add(screw);
                    }
                    break;

                case TapDetectionMode.SphereCast:
                    RaycastHit[] sphereHits = Physics.SphereCastAll(ray, tapRadius, 100f, interactionLayerMasks);
                    foreach (var hit in sphereHits)
                    {
                        Debug.DrawLine(ray.origin, hit.point, Color.cyan, 1f);
                        Screw screw = hit.collider.GetComponent<Screw>();
                        if (screw != null) candidates.Add(screw);
                    }
                    break;

                case TapDetectionMode.RaycastAll:
                    RaycastHit[] hits = Physics.RaycastAll(ray, 100f, interactionLayerMasks);
                    foreach (var hit in hits)
                    {
                        Debug.DrawLine(ray.origin, hit.point, Color.magenta, 1f);
                        Screw screw = hit.collider.GetComponent<Screw>();
                        if (screw != null) candidates.Add(screw);
                    }
                    break;

                case TapDetectionMode.OverlapSphere:
                    if (Physics.Raycast(ray, out RaycastHit hit3, 100f, interactionLayerMasks))
                    {
                        Debug.DrawLine(ray.origin, hit3.point, Color.blue, 1f);
                        Collider[] nearby = Physics.OverlapSphere(hit3.point, tapRadius, interactionLayerMasks);
                        foreach (var col in nearby)
                        {
                            Screw screw = col.GetComponent<Screw>();
                            if (screw != null) candidates.Add(screw);
                        }
                    }
                    break;
            }

            if (candidates.Count > 0)
            {
                Screw closest = null;
                float minDist = float.MaxValue;

                foreach (var screw in candidates)
                {
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(screw.transform.position);
                    float dist = Vector2.Distance(inputPosition, (Vector2)screenPos);

                    if (dist < minDist)
                    {
                        minDist = dist;
                        closest = screw;
                    }
                }

                if (closest != null)
                {
                    Debug.DrawLine(ray.origin, closest.transform.position, Color.red, 1.5f);
                }

                return closest;
            }

            return null;
        }

        private void TryRemoveScrew(Vector3 inputPosition)
        {
            DOVirtual.DelayedCall(0.1f, () =>
            {
                //Debug.LogError("Try Removing ");
                Screw screw = GetScrewUnderTouch(inputPosition);
             //   Debug.LogError("Screw Found : " + screw.gameObject.name);

                if (screw != null)
                {
                   // Debug.LogError("Screw Can Remove : " + screw.CanRemove());

                    if (screw.CanRemove())
                    {
                        screw.RemoveScrew();
                        PlayScrewParticle(screw.transform.position, screw.gameObject);
                    }
                    else
                    {
                        // vibration on blocked screw if needed
                    }
                }
            });
            
        }

        private void RotateObject(Vector2 delta)
        {
            Vector3 rotation = new Vector3(
                -delta.y * rotationSpeed * Time.deltaTime,
                -delta.x * rotationSpeed * Time.deltaTime,
                0
            );
            transform.Rotate(rotation, Space.World);
        }

        public void ResetRotation()
        {
            transform.rotation = initialRotation;
        }

        private void PlayScrewParticle(Vector3 position, GameObject ChildofScrew)
        {
            if (GameManager.Instance.ParticleScrew == null) return;

            GameObject particleInstance = Instantiate(GameManager.Instance.ParticleScrew, position, Quaternion.identity);
            particleInstance.transform.parent = ChildofScrew.transform;
            particleInstance.transform.localScale = new Vector3(0.03f, 0.03f, 0.03f);

            ParticleSystem ps = particleInstance.GetComponent<ParticleSystem>();
            var col = ps.colorOverLifetime;
            col.enabled = true;

            switch (ChildofScrew.GetComponent<Screw>().ScrewColor)
            {
                case MyColor.YELLOW: col.color = new ParticleSystem.MinMaxGradient(YellowGradient); break;
                case MyColor.BLUE: col.color = new ParticleSystem.MinMaxGradient(BlueGradient); break;
                case MyColor.BROWN: col.color = new ParticleSystem.MinMaxGradient(BrownGradient); break;
                case MyColor.GRAY: col.color = new ParticleSystem.MinMaxGradient(GreyGradient); break;
                case MyColor.GREEN: col.color = new ParticleSystem.MinMaxGradient(GreenGradient); break;
                case MyColor.ORANGE: col.color = new ParticleSystem.MinMaxGradient(OrangeGradient); break;
                case MyColor.PINK: col.color = new ParticleSystem.MinMaxGradient(PinkGradient); break;
                case MyColor.PURPLE: col.color = new ParticleSystem.MinMaxGradient(PurpleGradient); break;
                case MyColor.RED: col.color = new ParticleSystem.MinMaxGradient(RedGradient); break;
            }

            if (ps != null)
            {
                Destroy(particleInstance, ps.main.duration + ps.main.startLifetime.constantMax);
            }
            else
            {
                Destroy(particleInstance, 2f);
            }
        }
    }
}
