using System.Text;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class NetworkMovementController : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpaceshipController spaceshipController;

    [Header("Tuning")]
    [SerializeField] private int _networkStateSendRate = 2;
    [SerializeField] private float _positionCorrectionSpeed = 10f;
    [SerializeField] private float _rotationCorrectionSpeed = 10f;
    [SerializeField] private float _positionErrorThreshold = 0.05f;
    [SerializeField] private float _largeErrorThreshold = 1.0f;
    [SerializeField] private float _largeErrorCorrectionMultiplier = 2.5f;
    public static NetworkMovementController LocalInstance { get; private set; }
    public int CurrentSendRate => _networkStateSendRate;
    public float CurrentCorrectionSpeed => _positionCorrectionSpeed;
    public float CurrentErrorThreshold => _positionErrorThreshold;

    private EngineController engineController;

    private struct InputPayload : INetworkSerializable
    {
        public int Tick;
        public Vector2 MoveInput;
        public float TurnInput;
        public bool IsBoosting;
        public bool Handbrake;
        public bool ToggleRCS;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref MoveInput);
            serializer.SerializeValue(ref TurnInput);
            serializer.SerializeValue(ref IsBoosting);
            serializer.SerializeValue(ref Handbrake);
            serializer.SerializeValue(ref ToggleRCS);
        }
    }

    private struct StatePayload : INetworkSerializable
    {
        public int Tick;
        public Vector2 Position;
        public float Rotation;
        public Vector2 Velocity;
        public float AngularVelocity;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Tick);
            serializer.SerializeValue(ref Position);
            serializer.SerializeValue(ref Rotation);
            serializer.SerializeValue(ref Velocity);
            serializer.SerializeValue(ref AngularVelocity);
        }
    }

    private NetworkVariable<StatePayload> serverState = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private InputPayload lastSentInput;
    private int clientTick;
    private int serverTick;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spaceshipController == null) spaceshipController = GetComponent<SpaceshipController>();
    }

    public override void OnNetworkSpawn()
    {
        spaceshipController.OnDataInitialized += OnShipDataInitialized;

        if (!IsOwner)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (IsClient)
        {
            serverState.OnValueChanged += OnServerStateChanged;
            if (GameSettingsManager.Instance != null)
            {
                GameSettingsManager.Instance.CurrentProfile.OnValueChanged += OnTuningProfileChanged;
                ApplyTuningProfile(GameSettingsManager.Instance.CurrentProfile.Value);
            }
        }
    }

    public override void OnNetworkDespawn()
    {
        if (spaceshipController != null)
        {
            spaceshipController.OnDataInitialized -= OnShipDataInitialized;
        }
        if (IsClient)
        {
            serverState.OnValueChanged -= OnServerStateChanged;
            if (GameSettingsManager.Instance != null)
            {
                GameSettingsManager.Instance.CurrentProfile.OnValueChanged -= OnTuningProfileChanged;
            }
        }
    }

    private void OnTuningProfileChanged(NetworkTuningProfile previous, NetworkTuningProfile current)
    {
        ApplyTuningProfile(current);
    }

    private void ApplyTuningProfile(NetworkTuningProfile profile)
    {
        if (profile.SendRate == 0) return;

        int oldSendRate = _networkStateSendRate;

        _networkStateSendRate = profile.SendRate;
        _positionCorrectionSpeed = profile.PositionSpeed;
        _rotationCorrectionSpeed = profile.RotationSpeed;
        _positionErrorThreshold = profile.ErrorThreshold;
        _largeErrorThreshold = profile.LargeErrorThreshold;
        _largeErrorCorrectionMultiplier = profile.LargeErrorCorrectionMultiplier;

        if (_networkStateSendRate < 1) _networkStateSendRate = 1;

        if (IsOwner)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"===== [Network Profile Updated for '{gameObject.name}'] =====");
            sb.AppendLine($"Source Game Mode: {GameSettingsManager.Instance.CurrentProfile.Value.SendRate} (Value from manager)");
            sb.AppendLine($"Send Rate: {oldSendRate} -> {_networkStateSendRate}");
            sb.AppendLine($"Correction Speed (Pos/Rot): {_positionCorrectionSpeed} / {_rotationCorrectionSpeed}");
            sb.AppendLine($"Standard Error Threshold: {_positionErrorThreshold}");
            sb.AppendLine($"Large Error Threshold (Collision): {_largeErrorThreshold}");
            sb.AppendLine($"Large Error Multiplier: x{_largeErrorCorrectionMultiplier}");
            sb.AppendLine("==========================================================");

            Debug.Log(sb.ToString(), this);
        }
    }

    private void OnShipDataInitialized()
    {
        engineController = spaceshipController.EngineController;
        if (IsOwner)
        {
            var cameraController = CameraController.LocalPlayerCamera;
            if (cameraController != null)
            {
                cameraController.SetTarget(transform, spaceshipController.Data.shipClass);
            }
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        lastSentInput.MoveInput.y = Input.GetAxis("Vertical");
        lastSentInput.TurnInput = Input.GetAxis("Horizontal");
        lastSentInput.Handbrake = Input.GetKey(KeyCode.Space);
        lastSentInput.IsBoosting = !lastSentInput.Handbrake && Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.R))
        {
            lastSentInput.ToggleRCS = !lastSentInput.ToggleRCS;
        }
    }

    private void FixedUpdate()
    {
        if (spaceshipController.Data == null || engineController == null) return;

        if (IsServer) serverTick++;
        if (IsOwner) clientTick++;

        if (IsServer)
        {
            if (engineController.IsOperational)
            {
                ApplyMovement(lastSentInput);
            }

            if (serverTick % _networkStateSendRate == 0)
            {
                StatePayload state = new()
                {
                    Tick = lastSentInput.Tick,
                    Position = rb.position,
                    Rotation = rb.rotation,
                    Velocity = rb.linearVelocity,
                    AngularVelocity = rb.angularVelocity
                };
                serverState.Value = state;
            }
        }

        if (IsOwner)
        {
            lastSentInput.Tick = clientTick;
            SubmitInputServerRpc(lastSentInput);

            if (engineController.IsOperational)
            {
                ApplyMovement(lastSentInput);
            }
        }
    }

    private void ApplyMovement(InputPayload input)
    {
        engineController.ApplyMovement(input.MoveInput, input.TurnInput, input.Handbrake, input.IsBoosting, input.ToggleRCS);
    }

    private void OnServerStateChanged(StatePayload previousValue, StatePayload newState)
    {
        if (IsOwner && !IsServer)
        {
            float positionError = Vector2.Distance(rb.position, newState.Position);

            float currentPositionCorrectionSpeed = _positionCorrectionSpeed;
            if (positionError > _largeErrorThreshold)
            {
                currentPositionCorrectionSpeed *= _largeErrorCorrectionMultiplier;
            }

            if (positionError > _positionErrorThreshold)
            {
                rb.position = Vector2.Lerp(rb.position, newState.Position, Time.fixedDeltaTime * currentPositionCorrectionSpeed);
                rb.linearVelocity = newState.Velocity; // Always snap velocity on a correction
            }

            rb.rotation = Mathf.LerpAngle(rb.rotation, newState.Rotation, Time.fixedDeltaTime * _rotationCorrectionSpeed);
            rb.angularVelocity = newState.AngularVelocity; // Always snap angular velocity
        }
        else if (!IsOwner)
        {
            rb.position = Vector2.Lerp(rb.position, newState.Position, Time.fixedDeltaTime * _positionCorrectionSpeed);
            rb.rotation = Mathf.LerpAngle(rb.rotation, newState.Rotation, Time.fixedDeltaTime * _rotationCorrectionSpeed);
        }
    }

    [ServerRpc]
    private void SubmitInputServerRpc(InputPayload payload)
    {
        lastSentInput = payload;
    }
}