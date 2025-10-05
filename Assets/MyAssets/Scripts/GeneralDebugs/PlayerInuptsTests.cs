using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

[RequireComponent(typeof(ReactorController))]
public class PlayerInputsTests : NetworkBehaviour
{
    [Header("Configuration")]
    [Tooltip("Assign a ScriptableObject that defines the weapon fire action.")]
    [SerializeField] private ReactorActionSO _weaponFireAction;
    [Tooltip("Check this to display the live networked reactor state on screen.")]
    [SerializeField] private bool _showDebugUI = true;

    private ReactorController _reactor;
    private GUIStyle _debugStyle;
    private Texture2D _iconTexture;
    [SerializeField] private Vector2 _iconSize = new(64, 64);

    private string _debugText;
    private bool _isReactorReadyForDebug;
    private Vector2 _cursorWorldPosition;
    private SpaceshipController _spaceshipController;
    private struct TestInputPayload : INetworkSerializable
    {
        public bool IsFiring;
        public bool IsVenting;
        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref IsFiring);
            serializer.SerializeValue(ref IsVenting);
        }
    }

    private TestInputPayload _clientInput;

    #region Unity & Network Callbacks

    private void Awake()
    {
        _reactor = GetComponent<ReactorController>();
        _spaceshipController = GetComponentInParent<SpaceshipController>();
        _debugText = "Waiting for Reactor to initialize...";
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            GetComponentInParent<SpaceshipController>().OnDataInitialized += InitializeDebugUI;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        if (CameraController.LocalPlayerCamera == null) return;

        HandleInput();

        UpdateDebugInfo();
    }

    private void FixedUpdate()
    {
        if (IsOwner)
        {
            SubmitInputServerRpc(_clientInput);
        }

        if (IsServer && _clientInput.IsFiring)
        {
            ApplyContinuousHeat();
        }
    }

    private void OnGUI()
    {
        if (!_showDebugUI || !IsOwner || _debugStyle == null) return;

        Rect rect = new(10, 10, 350, 220);
        GUI.Box(rect, GUIContent.none);

        GUI.Label(rect, _debugText, _debugStyle);

        if (_iconTexture != null)
        {
            Rect iconRect = new(rect.xMax + 10, rect.y, _iconSize.x, _iconSize.y);
            GUI.DrawTexture(iconRect, _iconTexture);
        }
    }
    #endregion

    #region Input & RPC Logic

    private void UpdateDebugInfo()
    {
        if (!_isReactorReadyForDebug)
        {
            if (_reactor != null && _reactor.runtimeData != null && _reactor.runtimeData.reactorData != null)
            {
                _isReactorReadyForDebug = true;
            }
            else
            {
                return;
            }
        }

        var sb = new System.Text.StringBuilder();

        sb.AppendLine($"-- NETWORKED REACTOR STATE --");
        sb.AppendLine($"Reactor: {_reactor.runtimeData.reactorData.reactorName}");
        sb.AppendLine($"Temperature: {_reactor.Temperature:F0} / {_reactor.runtimeData.maxTemperature:F0}");
        sb.AppendLine($"Critical Temp: {_reactor.runtimeData.criticalTemperature:F0}");
        sb.AppendLine($"Current State: {_reactor.CurrentState}");
        sb.AppendLine($"Venting Status: {_reactor.VentingStatus}");
        sb.AppendLine($"Can Perform Actions: {_reactor.CanPerformActions}");
        sb.AppendLine($"Is Overloaded: {_reactor.runtimeData.isOverloaded}");
        sb.AppendLine($"\n-- COOLDOWNS --");
        if (_reactor.runtimeData.manualVentCooldownTimer > 0)
        {
            sb.AppendLine($"Manual Vent CD: {_reactor.runtimeData.manualVentCooldownTimer:F1}s");
        }
        else
        {
            sb.AppendLine($"Manual Vent: Ready");
        }
        if (_reactor.runtimeData.shutdownCooldownTimer > 0)
        {
            sb.AppendLine($"System Shutdown CD: {_reactor.runtimeData.shutdownCooldownTimer:F1}s");
        }

        _debugText = sb.ToString();
    }

    private void HandleInput()
    {
        if (CameraController.LocalPlayerCamera?.Cam == null) return;

        _cursorWorldPosition = CameraController.LocalPlayerCamera.Cam.ScreenToWorldPoint(Input.mousePosition);

        if (_spaceshipController != null)
            _spaceshipController.UpdateAimTarget(_cursorWorldPosition);

        if (_weaponFireAction == null) return;

        if (_weaponFireAction.isContinuous)
        {
            _clientInput.IsFiring = Input.GetMouseButton(0);
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                SubmitSingleShotServerRpc();
            }
        }

        _clientInput.IsVenting = Input.GetKey(KeyCode.V);
    }

    [ServerRpc]
    private void SubmitInputServerRpc(TestInputPayload payload)
    {
        _clientInput = payload;

        if (_clientInput.IsVenting && _reactor.VentingStatus != VentingStatus.ManualVenting)
        {
            _reactor.StartManualVentingServerRpc();
        }
        else if (!_clientInput.IsVenting && _reactor.VentingStatus == VentingStatus.ManualVenting)
        {
            _reactor.StopManualVentingServerRpc();
        }
    }

    [ServerRpc]
    private void SubmitSingleShotServerRpc()
    {
        if (_reactor != null && _weaponFireAction != null)
        {
            _reactor.AddHeatFromAction(_weaponFireAction.actionType, false, _weaponFireAction.heatGenerated);
        }
    }

    private void ApplyContinuousHeat()
    {
        if (_reactor != null && _weaponFireAction != null)
        {
            _reactor.AddHeatFromAction(_weaponFireAction.actionType, true, _weaponFireAction.heatGenerated);
        }
    }

    private void InitializeDebugUI()
    {
        _debugStyle = new GUIStyle
        {
            fontSize = 16,
            padding = new RectOffset(10, 10, 10, 10)
        };
        _debugStyle.normal.textColor = Color.white;

        _iconTexture = _reactor.runtimeData.reactorData.reactorSprite.texture;
    }
    #endregion
}