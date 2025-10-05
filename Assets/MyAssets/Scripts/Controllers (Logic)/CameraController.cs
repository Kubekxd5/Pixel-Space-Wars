using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Following")]
    [SerializeField] private Vector3 offset = new(0f, 0f, -20f);
    [Range(0.01f, 1f)]
    [SerializeField] private float smoothSpeed = 0.04f;

    [Header("Dynamic Zoom Settings")]
    [SerializeField] private bool enableDynamicZoom = true;
    [SerializeField] private float minZoom = 8f;   // The closest anyone can possibly zoom in.
    [SerializeField] private float maxZoom = 25f;  // The furthest anyone can possibly zoom out.
    [SerializeField] private float zoomLerpSpeed = 0.1f;

    [Header("Manual Zoom (Scroll Wheel)")]
    [SerializeField] private bool enableManualZoom = true;
    [SerializeField] private float manualZoomSpeed = 5f;

    [Header("Velocity Zoom Multiplier")]
    [Tooltip("How much the camera zooms out at max speed. 1.0 = no zoom, 1.5 = 50% extra zoom.")]
    [Range(1f, 2f)]
    [SerializeField] private float maxVelocityZoomMultiplier = 1.25f;
    public Camera Cam { get; private set; }
    private Rigidbody2D targetRigidbody;
    private float currentBaseZoom;
    private float currentShipMinZoom;
    private float currentShipMaxZoom;
    private Coroutine shakeCoroutine;

    public static CameraController LocalPlayerCamera { get; private set; }

    private void Awake()
    {
        if (LocalPlayerCamera != null && LocalPlayerCamera != this)
        {
            Destroy(gameObject);
            return;
        }
        LocalPlayerCamera = this;
        Cam = GetComponent<Camera>();
    }

    public void SetTarget(Transform newTarget, ShipClass shipClass)
    {
        Debug.Log($"CAMERA TARGET SET! Target: {newTarget.name}, Class: {shipClass}", newTarget);

        target = newTarget;

        if (target == null)
        {
            targetRigidbody = null;
            return;
        }

        target.TryGetComponent<Rigidbody2D>(out targetRigidbody);
        CalculateBaseZoomForShip(shipClass);
    }
    private void Update()
    {
        if (enableManualZoom && target != null)
        {
            HandleManualZoom();
        }
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        if (enableDynamicZoom)
        {
            UpdateDynamicZoom();
        }
    }
    private void CalculateBaseZoomForShip(ShipClass shipClass)
    {
        float t = shipClass switch
        {
            ShipClass.Corvette => 0.0f,
            ShipClass.Frigate => 0.1f,
            ShipClass.Destroyer => 0.125f,
            ShipClass.Cruiser => 0.2f,
            ShipClass.Capital => 0.25f,
            _ => 0.5f,
        };

        currentShipMinZoom = Mathf.Lerp(minZoom, maxZoom * 0.5f, t);
        currentShipMaxZoom = maxZoom;
        currentBaseZoom = currentShipMinZoom;
    }

    private void HandleManualZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            currentBaseZoom -= scrollInput * manualZoomSpeed;

            currentBaseZoom = Mathf.Clamp(currentBaseZoom, currentShipMinZoom, currentShipMaxZoom);
        }
    }

    private void UpdateDynamicZoom()
    {
        float finalTargetZoom = currentBaseZoom;

        if (targetRigidbody != null)
        {
            float maxSpeedInGame = 250f;
            float speedRatio = Mathf.Clamp01(targetRigidbody.linearVelocity.magnitude / maxSpeedInGame);
            float velocityMultiplier = Mathf.Lerp(1f, maxVelocityZoomMultiplier, speedRatio);
            finalTargetZoom *= velocityMultiplier;
        }

        Cam.orthographicSize = Mathf.Lerp(Cam.orthographicSize, finalTargetZoom, zoomLerpSpeed);
    }

    /// <summary>
    /// Triggers a camera shake effect.
    /// </summary>
    /// <param name="duration">How long the shake should last.</param>
    /// <param name="magnitude">How intense the shake should be.</param>
    public void Shake(float duration, float magnitude)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
}