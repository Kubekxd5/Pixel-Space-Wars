using UnityEngine;
using Unity.Netcode;
#if UNITY_EDITOR
using UnityEditor; // Make sure to include this for Handles.Label
#endif

public class EngineDebug : NetworkBehaviour
{
    [Header("Debug")]
    [Tooltip("Check this to display the live engine state on screen.")]
    [SerializeField] private bool _showDebugUI = true;
    [SerializeField] private bool drawGizmos = true;

    [SerializeField] private EngineController engineController;
    private Rigidbody2D rb;
    private SpaceshipSO spaceshipData;
    private bool isInAtmosphere;

    private GUIStyle _debugStyle;
    private string _debugText;
    private bool _isEngineReadyForDebug;

    #region Unity & Network Callbacks

    private void Awake()
    {
        engineController = GetComponent<EngineController>();
        rb = GetComponentInParent<Rigidbody2D>();
        _debugText = "Waiting for Engine to initialize...";
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            var spaceshipController = GetComponentInParent<SpaceshipController>();
            if (spaceshipController != null)
            {
                spaceshipController.OnDataInitialized += InitializeDebugUI;
            }
        }
    }

    private void Update()
    {
        if (!IsOwner || !_showDebugUI) return;

        UpdateDebugInfo();
    }

    private void OnGUI()
    {
        if (!_showDebugUI || !IsOwner || _debugStyle == null) return;

        float boxWidth = 400;
        float boxHeight = 250;
        float margin = 10;

        float xPos = Screen.width - boxWidth - margin;
        float yPos = margin;

        Rect rect = new(xPos, yPos, boxWidth, boxHeight);
        GUI.Box(rect, GUIContent.none);

        GUI.Label(rect, _debugText, _debugStyle);
    }

    #endregion

    private void UpdateDebugInfo()
    {
        if (!_isEngineReadyForDebug)
        {
            if (engineController != null && engineController.RuntimeStats != null && spaceshipData != null)
            {
                _isEngineReadyForDebug = true;
            }
            else
            {
                _debugText = "Waiting for Engine data...";
                return;
            }
        }

        EngineRuntimeData runtimeStats = engineController.RuntimeStats;
        EngineData baseEngineData = spaceshipData.engine;
        isInAtmosphere = engineController.IsInAtmosphere;

        _debugText =
            $"-- REALTIME ENGINE STATE --\n" +
            $"Flight Mode: {(isInAtmosphere ? "Atmosphere" : "Space")}\n" +
            $"Speed: {(rb.linearVelocity.magnitude * 3.6f):F1} km/h\n" +
            $"Acceleration: {runtimeStats.acceleration:F1} (Base: {baseEngineData.acceleration:F1})\n" +
            $"Max Velocity: {runtimeStats.maxVelocity * 3.6f:F1} km/h (Base: {baseEngineData.maxVelocity:F1} km/h)\n" +
            $"Min Velocity: {runtimeStats.minVelocity * 3.6f:F1} km/h (Base: {baseEngineData.minVelocity:F1} km/h)\n" +
            $"Maneuverability: {runtimeStats.maneuverability:F1} (Base: {baseEngineData.maneuverability:F1})\n" +
            $"Max Angular Velocity: {runtimeStats.maxAngularVelocity:F1} (Base: {baseEngineData.maxAngularVelocity:F1})\n" +
            $"Angular Dampening: {runtimeStats.angularDampening:F1} (Base: {baseEngineData.angularDampening:F1})\n" +
            $"Handbrake Force: {runtimeStats.handbrakeForce:F1} (Base: {baseEngineData.handbrakeForce:F1})\n" +
            $"Is Boosting: {runtimeStats.isBoosting}\n" +
            $"RCS Turned: {runtimeStats.toggleRCS}\n" +
            $"RCS Strength: {runtimeStats.RCS_Strength:F2}";
    }

    private void InitializeDebugUI()
    {
        spaceshipData = GetComponentInParent<SpaceshipController>().Data;
        isInAtmosphere = engineController.IsInAtmosphere;

        _debugStyle = new GUIStyle
        {
            fontSize = 16,
            padding = new RectOffset(10, 10, 10, 10)
        };
        _debugStyle.normal.textColor = Color.white;
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos || rb == null) return;
        Vector3 pos3D = rb.gameObject.transform.position;

        // Linear Velocity (Green)
        Gizmos.color = Color.green;
        Vector3 velocity3D = new(rb.linearVelocity.x, rb.linearVelocity.y, 0f);
        Gizmos.DrawLine(pos3D, pos3D + velocity3D);

        // Forward Direction (Cyan)
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pos3D, pos3D + transform.up * 5f);
        Vector3 velocityEndpoint = pos3D + transform.up * 5f;

        // Angular Velocity (Red)
        Gizmos.color = Color.red;
        float angle = -rb.angularVelocity * -1f;
        Vector3 rotated = Quaternion.Euler(0, 0, angle) * transform.up;
        Gizmos.DrawLine(velocityEndpoint, pos3D + rotated * 3f);

        #if UNITY_EDITOR
        if (engineController != null)
        {
            float displayVel = rb.linearVelocity.magnitude;
            if (!engineController.IsInAtmosphere) displayVel *= 100f;

            UnityEditor.Handles.Label(rb.gameObject.transform.position + Vector3.up * 2,
                "Speed: " + (displayVel * 3.6f).ToString("F1") + " km/h");
        }
        #endif
    }
}