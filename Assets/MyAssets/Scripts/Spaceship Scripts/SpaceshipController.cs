using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using static SpaceshipSO;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PolygonCollider2D))]
public class SpaceshipController : NetworkBehaviour
{
    //public static SpaceshipController LocalPlayerShip { get; private set; }
    public event Action OnDataInitialized;

    [Header("Data References")]
    [SerializeField] private SpaceshipSO _spaceshipData;
    [SerializeField] private RoleModifierSO _roleModifierSO;
    [SerializeField] private Material[] _materials;
    [SerializeField] private SpaceshipDatabaseSO _shipDatabase;
    [SerializeField] private ShipRoleDatabaseSO _shipRoleDatabase;

    public SpaceshipSO Data => _spaceshipData;
    public RoleModifierSO Role => _roleModifierSO;
    public Material[] Materials => _materials;
    public ReactorController ReactorController => _reactorController;
    public EngineVisualsController EngineVisualsController => _engineVisualsController;
    public SpaceshipVisualsController SpaceshipVisualsController => _visualsController;
    public SpaceshipFactionSO FactionData { get; set; }
    public EngineController EngineController => _engineController;


    [Header("Logic Controllers")]
    [SerializeField] private EngineController _engineController;
    [SerializeField] private ReactorController _reactorController;
    [SerializeField] private HullController _hullController;
    [SerializeField] private ShieldController _shieldController;
    [SerializeField] private SubsystemsController _subsystemsController;

    [Header("Weapons")]
    private List<WeaponSlotController> _hardpoints = new();
    [SerializeField] private GameObject _shipWeaponSlotsChild;  // Where weapons slots should be instantiated within the ship
    [SerializeField] private GameObject _hardpointPrefab;       // Prefab of hardpoint (that holds WeaponSlotController

    [Header("Visual Controllers")]
    [SerializeField] private SpaceshipVisualsController _visualsController;
    [SerializeField] private EngineVisualsController _engineVisualsController;

    [SerializeField] private PlayerInputsTests _PlayerInputs;

    [Header("Status Effects")]
    public readonly List<StatusEffects> activeStatusEffects = new();

    #region Network Variables
    public NetworkVariable<bool> IsEngineOperational { get; } = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> IsWeaponsOperational { get; } = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> IsPlayerDead { get; } = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private readonly NetworkVariable<FixedString64Bytes> _networkFactionName = new();
    private readonly NetworkVariable<FixedString64Bytes> _networkShipName = new();
    #endregion

    public Rigidbody2D rb;
    private PolygonCollider2D _polyCollider;
    private Material _emissionMaterial;
    private readonly SpaceshipFactionSO _factionData;
    private Coroutine _miniaturizeCoroutine;
    private bool _hasCooledDown = false;

    #pragma warning disable
        [SerializeField] bool _isEverythingInitialized = false;
    #pragma

    #region Unity & Network Callbacks
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _polyCollider = GetComponent<PolygonCollider2D>();
    }

    public override void OnNetworkSpawn()
    {
        if (_visualsController != null)
        {
            _emissionMaterial = _visualsController.SpriteRenderer.material;
        }

        IsPlayerDead.OnValueChanged += OnDeathStateChanged;
        _networkFactionName.OnValueChanged += OnShipDataChanged;
        _networkShipName.OnValueChanged += OnShipDataChanged;

        if (!string.IsNullOrEmpty(_networkFactionName.Value.ToString()))
        {
            Debug.Log($"Spawning ship with {_networkFactionName.Value}");
            LoadShipData();
        }
    }

    public override void OnNetworkDespawn()
    {
        IsPlayerDead.OnValueChanged -= OnDeathStateChanged;
        _networkFactionName.OnValueChanged -= OnShipDataChanged;
        _networkShipName.OnValueChanged -= OnShipDataChanged;
    }
    #endregion

    #region Initialization
    public void SetShipData(string factionName, string shipName)
    {
        _networkFactionName.Value = factionName;
        _networkShipName.Value = shipName;
    }

    private void OnShipDataChanged(FixedString64Bytes previousValue, FixedString64Bytes newValue)
    {
        LoadShipData();
    }

    private void LoadShipData()
    {
        string faction = _networkFactionName.Value.ToString();
        string ship = _networkShipName.Value.ToString();

        if (string.IsNullOrEmpty(faction) || string.IsNullOrEmpty(ship)) return;

        SpaceshipFactionSO factionSO = _shipDatabase.GetFactionByName(faction);
        if (factionSO == null) return;

        FactionData = factionSO;

        _spaceshipData = FactionData.GetSpaceshipByName(ship);

        _spaceshipData = FactionData.GetSpaceshipByName(ship);
        if (_spaceshipData == null)
        {
            Debug.LogError($"Ship '{ship}' not found in faction '{faction}'.", this);
            return;
        }

        _roleModifierSO = _shipRoleDatabase.GetModifier(_spaceshipData.shipRole);
        if (_roleModifierSO == null)
        {
            Debug.LogError($"RoleModifier for role '{_spaceshipData.shipRole}' not found.", this);
            return;
        }

        InitializeSubSystems();
    }

    private void InitializeSubSystems()
    {
        if (Data == null) return;

        // Initialize visual controllers first
        _visualsController.Initialize(this);
        _engineVisualsController.Initialize(_visualsController.MainTrails);


        // Initialize all logic controllers
        _engineController.Initialize(this);
        StartCoroutine(_reactorController.Initialize(this));

        rb.useAutoMass = false;

        InitializeWeapons();

        _isEverythingInitialized = true;

        OnDataInitialized?.Invoke();
    }

    private void InitializeWeapons()
    {
        foreach (Transform child in _shipWeaponSlotsChild.transform)
        {
            Destroy(child.gameObject);
        }
        _hardpoints.Clear();

        if (Data.hardpoints == null || _hardpointPrefab == null) return;

        foreach (var hardpointDefinition in Data.hardpoints)
        {
            if (hardpointDefinition.typeOfMount == null) continue;

            GameObject hardpointGO = Instantiate(_hardpointPrefab, _shipWeaponSlotsChild.transform);
            hardpointGO.transform.localPosition = hardpointDefinition.mountPosition;
            hardpointGO.transform.localEulerAngles = hardpointDefinition.mountRotation;
            hardpointGO.name = hardpointDefinition.hardpointName;

            WeaponSlotController slotController = hardpointGO.GetComponent<WeaponSlotController>();

            if (slotController != null)
            {
                slotController.Initialize(hardpointDefinition, this);

                if (hardpointDefinition.defaultCore != null)
                {
                    if (hardpointDefinition.defaultCore.requiredMountSize <= hardpointDefinition.typeOfMount.size)
                    {
                        slotController.EquipCore(hardpointDefinition.defaultCore);
                    }
                    else
                    {
                        Debug.LogWarning($"Cannot equip default core '{hardpointDefinition.defaultCore.weaponName}' " +
                            $"onto mount '{hardpointDefinition.typeOfMount.mountName}'. " +
                            $"Core requires size {hardpointDefinition.defaultCore.requiredMountSize} " +
                            $"but mount is size {hardpointDefinition.typeOfMount.size}.", this);
                    }
                }
                _hardpoints.Add(slotController);
            }
        }
    }
    #endregion

    #region Death & Respawn
    private void OnDeathStateChanged(bool wasDead, bool isDead)
    {
        if (isDead)
        {
            _visualsController?.DisableEngines();

            if (rb != null)
            {
                rb.useAutoMass = false;
                rb.mass /= 2f;
            }

            if (_hasCooledDown) StopCoroutine(EmissionCoolingDown());
        }
        else
        {
            OnRespawn();
        }
    }

    private void OnRespawn()
    {
        if (_visualsController != null)
        {
            _visualsController.SpriteRenderer.color = Color.white;
            _visualsController.SpriteRenderer.material = _materials[0];
            _emissionMaterial = _visualsController.SpriteRenderer.material;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SpaceShipDeathSequenceServerRpc(Color newColor, int materialIndex, bool miniaturize, float time)
    {
        if (IsPlayerDead.Value) return;
        DisableAllSystems();

        if (miniaturize)
        {
            _visualsController.SpriteRenderer.material = _materials[materialIndex];
            MiniaturizeShipClientRpc(time, newColor, materialIndex);
        }
        else
        {
            FinishDeathSequence(newColor, materialIndex);
        }
    }
    private void FinishDeathSequence(Color color, int materialIndex)
    {
        Debug.Log($"Mateiral index: {materialIndex}");
        _visualsController.SpriteRenderer.material = _materials[materialIndex];

        IsPlayerDead.Value = true;
        gameObject.tag = "Wreck";
        ApplyDeathClientRpc(color, materialIndex);
    }

    [ClientRpc]
    private void ApplyDeathClientRpc(Color color, int materialIndex)
    {
        if (_visualsController == null) return;

        _visualsController.SpriteRenderer.sortingOrder -= 1;
        _visualsController.SpriteRenderer.color = color;
        
        foreach(var trail in _engineVisualsController.mainThrusters)
        {
            trail.trailRenderer.gameObject.SetActive(false);
        }

        if (materialIndex >= 0 && materialIndex < _materials.Length)
        {
            _visualsController.SpriteRenderer.material = _materials[materialIndex];
            _emissionMaterial = _visualsController.SpriteRenderer.material;
        }

        StartCoroutine(EmissionCoolingDown());
    }

    [ClientRpc]
    private void MiniaturizeShipClientRpc(float duration, Color color, int materialIndex)
    {
        if (_miniaturizeCoroutine != null) StopCoroutine(_miniaturizeCoroutine);
        _miniaturizeCoroutine = StartCoroutine(MiniaturizeEffect(duration, color, materialIndex));
        _polyCollider.enabled = false;
    }

    private static readonly int EmissionColorProp = Shader.PropertyToID("_EmissionColor");
    private static readonly int BorderColorProp = Shader.PropertyToID("_BorderColor");
    private static readonly int ColorProp = Shader.PropertyToID("_Color");
    private static readonly int EmissionProp = Shader.PropertyToID("_Emission");
    private IEnumerator EmissionCoolingDown()
    {
        if (_visualsController == null)
            yield break;

        _emissionMaterial = _visualsController.SpriteRenderer.material;
        ReactorSO reactorData = _reactorController.runtimeData.reactorData;

        Color hdrStartColor = reactorData.meltdownDeathColor;
        hdrStartColor *= 200f;
        Color hdrTargetColor = reactorData.wreckCooldownColor;
        hdrTargetColor *= 5f;

        Color ldrStartColor = reactorData.meltdownDeathColor;
        Color ldrTargetColor = reactorData.wreckCooldownColor;

        float duration = reactorData.wreckCoolTime;
        float elapsed = 0f;
        _hasCooledDown = false;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            if (_emissionMaterial.HasProperty(EmissionColorProp))
                _emissionMaterial.SetColor(EmissionColorProp, Color.Lerp(hdrStartColor, hdrTargetColor, progress));

            if (_emissionMaterial.HasProperty(BorderColorProp))
                _emissionMaterial.SetColor(BorderColorProp, Color.Lerp(hdrStartColor, hdrTargetColor, progress));

            if (_emissionMaterial.HasProperty(ColorProp))
                _emissionMaterial.SetColor(ColorProp, Color.Lerp(ldrStartColor, ldrTargetColor, progress));

            if (_emissionMaterial.HasProperty(EmissionProp))
                _emissionMaterial.SetFloat(EmissionProp, Mathf.Lerp(200f, 5f, progress));

            yield return null;
        }

        if (_emissionMaterial.HasProperty(EmissionColorProp)) _emissionMaterial.SetColor(EmissionColorProp, hdrTargetColor);
        if (_emissionMaterial.HasProperty(BorderColorProp)) _emissionMaterial.SetColor(BorderColorProp, hdrTargetColor);
        if (_emissionMaterial.HasProperty(ColorProp)) _emissionMaterial.SetColor(ColorProp, ldrTargetColor);
        if (_emissionMaterial.HasProperty(EmissionProp)) _emissionMaterial.SetFloat(EmissionProp, 5f);

        _hasCooledDown = true;
    }

    private IEnumerator MiniaturizeEffect(float duration, Color color, int materialIndex)
    {
        Vector3 initialScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, elapsed / duration);
            yield return null;
        }

        transform.localScale = Vector3.zero;

        MiniaturizeFinishedServerRpc(color, materialIndex);
    }

    [ServerRpc(RequireOwnership = false)]
    private void MiniaturizeFinishedServerRpc(Color color, int materialIndex)
    {
        FinishDeathSequence(color, materialIndex);
    }
    #endregion

    #region Systems Management
    public IStatusEffectApplier GetSystem(SystemToImpact system)
    {
        return system switch
        {
            SystemToImpact.Engine => _engineController,
            SystemToImpact.Reactor => _reactorController,
            // Add other systems here
            _ => null,
        };
    }
    public void UpdateAimTarget(Vector2 targetPosition)
    {
        if (IsPlayerDead.Value || !IsWeaponsOperational.Value)
        {
            return;
        }

        foreach (var weapon in _hardpoints)
        {
            if (weapon != null)
            {
                weapon.AimAt(targetPosition);
            }
        }
    }

    public void ApplyStatusEffect(StatusEffects statusEffect)
    {
        if (statusEffect == null || statusEffect.impactedSystem == null || activeStatusEffects.Contains(statusEffect))
        {
            return;
        }

        if (activeStatusEffects.Contains(statusEffect)) return;

        activeStatusEffects.Add(statusEffect);
        foreach (var impact in statusEffect.impactedSystem)
        {
            if (impact == null) continue;

            IStatusEffectApplier target = GetSystem(impact.system);
            target?.ApplyEffect(impact, statusEffect);
        }
    }

    public void RemoveStatusEffect(StatusEffects statusEffect)
    {
        if (statusEffect == null || statusEffect.impactedSystem == null || !activeStatusEffects.Contains(statusEffect))
        {
            return;
        }

        if (activeStatusEffects.Remove(statusEffect))
        {
            foreach (var impact in statusEffect.impactedSystem)
            {
                if (impact == null) continue;

                IStatusEffectApplier target = GetSystem(impact.system);
                target?.RemoveEffect(impact, statusEffect);
            }
        }
    }

    public void DisableAllSystems()
    {
        if (!IsServer) return;

        IsEngineOperational.Value = false;
        IsWeaponsOperational.Value = false;

        Debug.Log("Spaceship Systems DISABLED.");
    }

    public void EnableAllSystems()
    {
        if (!IsServer) return;

        IsEngineOperational.Value = true;
        IsWeaponsOperational.Value = true;

        Debug.Log("Spaceship Systems RE-ENABLED.");
    }
    #endregion
}