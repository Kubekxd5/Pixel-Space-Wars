using UnityEngine;
using System.Collections.Generic;
public class WeaponSlotController : MonoBehaviour
{
    [Header("Prefab Child References")]
    [Tooltip("The child object that will be physically rotated to aim.")]
    [SerializeField] private Transform turretPivot;

    [Header("Equipped Core")]
    public WeaponCoreSO equippedCore; 
    private GameObject _currentWeaponVisualInstance;
    private Transform _muzzlePoint;                 
    private SpaceshipController _parentShip;
    public WeaponMountDataSO MountData { get; private set; }
    public float FinalTraverseSpeed { get; private set; }
    public float FinalFiringArc { get; private set; }

    // The Initialize method we discussed before
    public void Initialize(SpaceshipSO.Hardpoint definition, SpaceshipController parentShip)
    {
        this.MountData = definition.typeOfMount;
        this._parentShip = parentShip;
        this.name = definition.hardpointName;

        this.FinalTraverseSpeed = (definition.overrideTraverseSpeed > 0)
            ? definition.overrideTraverseSpeed
            : this.MountData.traverseSpeed;

        this.FinalFiringArc = (definition.overrideFiringArc > 0)
            ? definition.overrideFiringArc
            : this.MountData.firingArc;

        parentShip.rb.mass += MountData.mass;
    }

    // A method for the hangar UI to call
    public void EquipCore(WeaponCoreSO newCore)
    {
        this.equippedCore = newCore;

        if (_currentWeaponVisualInstance != null)
        {
            Destroy(_currentWeaponVisualInstance);
            _currentWeaponVisualInstance = null;
            _muzzlePoint = null;
        }

        if (newCore != null && newCore.weaponVisualPrefab != null)
        {
            _currentWeaponVisualInstance = Instantiate(newCore.weaponVisualPrefab, turretPivot);
            _muzzlePoint = _currentWeaponVisualInstance.transform.Find("MuzzlePoint");

            if (_muzzlePoint == null)
            {
                Debug.LogWarning($"Weapon Core '{newCore.weaponName}' has a visual prefab that is missing a child named 'MuzzlePoint'. Firing will not work.", this);
            }
        }
    }

    public void AimAt(Vector2 targetWorldPosition)
    {
        if (MountData == null || turretPivot == null)
        {
            return;
        }

        if (FinalFiringArc <= 0)
        {
            return;
        }

        Vector2 worldDirectionToTarget = targetWorldPosition - (Vector2)turretPivot.position;
        float targetLocalAngle = Vector2.SignedAngle(transform.up, worldDirectionToTarget);

        float halfArc = FinalFiringArc / 2f;
        float clampedLocalAngle = Mathf.Clamp(targetLocalAngle, -halfArc, halfArc);

        Quaternion targetLocalRotation = Quaternion.Euler(0, 0, clampedLocalAngle);

        float step = FinalTraverseSpeed * Time.deltaTime;

        turretPivot.localRotation = Quaternion.RotateTowards(
            turretPivot.localRotation,
            targetLocalRotation,
            step
        );
    }

    public void Fire()
    {
        // The firing logic goes here, spawning projectiles from the 'muzzlePoint' transform.
    }

    [SerializeField] private float viewRange = 10f;

    private void OnDrawGizmos()
    {
        if (MountData == null || turretPivot == null) return;

        Vector3 arcOrigin = turretPivot.position;

        Vector3 hardpointForward = transform.up;

        Quaternion leftRot = Quaternion.Euler(0, 0, -FinalFiringArc / 2f);
        Quaternion rightRot = Quaternion.Euler(0, 0, FinalFiringArc / 2f);
        Vector3 leftDir = leftRot * hardpointForward;
        Vector3 rightDir = rightRot * hardpointForward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(arcOrigin, arcOrigin + leftDir * viewRange);
        Gizmos.DrawLine(arcOrigin, arcOrigin + rightDir * viewRange);

        #if UNITY_EDITOR
                UnityEditor.Handles.color = new Color(0.0f, 0.5f, 0.5f, 0.01f);
                UnityEditor.Handles.DrawSolidArc(
                    arcOrigin,
                    Vector3.forward,
                    leftDir,
                    FinalFiringArc,
                    viewRange
                );
        #endif

        if (_muzzlePoint != null)
        {
            Vector3 muzzleOrigin = _muzzlePoint.position;

            Vector3 muzzleDirection = _muzzlePoint.up;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(muzzleOrigin, muzzleOrigin + muzzleDirection * viewRange);
        }
    }
}