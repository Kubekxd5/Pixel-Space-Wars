using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ExplosionController : NetworkBehaviour
{
    [Header("Data")]
    [Tooltip("Assign the ExplosionSO that defines this prefab's behavior.")]
    [SerializeField] private ExplosionSO _explosionData;
    public ExplosionSO ExplosionSO => _explosionData;

    private Vector3 _shipLocalScale;
    private NetworkObjectReference _targetToFollowRef;
    private readonly List<Collider2D> _hitResults = new();

    private SpaceshipController _serverShipController;
    private bool _serverMiniaturize;
    private float _serverMiniaturizeDuration;
    private Color _serverDeathColor;
    private int _serverMaterialIndex;
    public void Server_Initialize(SpaceshipController ship, bool miniaturize, float miniaturizeDuration, Color color, int index)
    {
        _serverShipController = ship;
        _serverMiniaturize = miniaturize;
        _serverMiniaturizeDuration = miniaturizeDuration;
        _serverDeathColor = color;
        _serverMaterialIndex = index;
    }

    public override void OnNetworkSpawn()
    {
        if (_explosionData == null)
        {
            Debug.LogError($"ExplosionController on '{gameObject.name}' has no ExplosionSO assigned!");
            if (IsServer) GetComponent<NetworkObject>().Despawn();
            else Destroy(gameObject);
            return;
        }

        if (IsServer)
        {
            if (_serverShipController != null && !_serverShipController.IsPlayerDead.Value)
            {
                _serverShipController.SpaceShipDeathSequenceServerRpc(
                    _serverDeathColor,
                    _serverMaterialIndex,
                    _serverMiniaturize,
                    _serverMiniaturize ? _serverMiniaturizeDuration : 0f
                );
            }

            InitializeExplosionClientRpc(
                _serverShipController.transform.localScale,
                _serverShipController.GetComponent<NetworkObject>()
            );
        }
    }

    [ClientRpc]
    private void InitializeExplosionClientRpc(Vector3 shipScale, NetworkObjectReference targetRef)
    {
        _shipLocalScale = shipScale;
        _targetToFollowRef = targetRef;

        StartCoroutine(StageExplosionCoroutine());
    }
    private IEnumerator StageExplosionCoroutine()
    {
        if (!IsServer) yield break;

        if (_serverShipController != null && !_serverShipController.IsPlayerDead.Value)
        {
            _serverShipController.SpaceShipDeathSequenceServerRpc(
                _serverDeathColor,
                _serverMaterialIndex,
                _serverMiniaturize,
                _serverMiniaturize ? _serverMiniaturizeDuration : 0f
            );
        }

        InitializeClientVisualsClientRpc(_serverShipController.transform.localScale, _serverShipController.GetComponent<NetworkObject>());

        for (int i = 0; i < _explosionData.stages; i++)
        {
            float currentMultiplier = Mathf.Pow(_explosionData.stageMultiplier, i);

            // 1. Server handles physics for this stage at the center point.
            ExplodeServerLogic(currentMultiplier);

            // 2. Server decides on a random position and rotation for the visuals.
            Vector2 randomOffset = Random.insideUnitCircle * _explosionData.stageRadius * _serverShipController.transform.localScale.x;
            float randomZRotation = Random.Range(0f, 360f);

            // 3. Server TELLS all clients to play the visuals at that exact position.
            PlayVisualsClientRpc(currentMultiplier, randomOffset, randomZRotation);

            if (_explosionData.explosionLeftovers != null)
            {
                Vector2 leftoverOffset = Random.insideUnitCircle * _explosionData.stageRadius * _serverShipController.transform.localScale.x;
                SpawnLeftoverVisualsClientRpc(i, leftoverOffset);
            }

            if (i < _explosionData.stages - 1)
            {
                yield return new WaitForSeconds(_explosionData.stageInterval);
            }
        }

        yield return new WaitForSeconds(_explosionData.explosionDuration);
        DespawnAndDestroy();
    }


    private void ExplodeServerLogic(float multiplier)
    {
        _hitResults.Clear();
        ContactFilter2D filter = new ContactFilter2D().NoFilter();

        switch (_explosionData.shapeType)
        {
            case ExplosionShapeType.Circle:
                Debug.DrawLine(transform.position, transform.position + Vector3.right * _explosionData.explosionHitRadius, Color.red, 1f);
                Physics2D.OverlapCircle(transform.position, _explosionData.explosionHitRadius * multiplier, filter, _hitResults);
                break;

            case ExplosionShapeType.Box:
                Debug.DrawLine(transform.position, transform.position + Vector3.right * _explosionData.explosionHitRadius, Color.red, 1f);
                Physics2D.OverlapBox(transform.position, _explosionData.boxDimensions * multiplier, 0f, filter, _hitResults);
                break;

            case ExplosionShapeType.CustomPolygon:
                if (_explosionData.polygonShapePrefab != null)
                {
                    GameObject shapeInstance = Instantiate(_explosionData.polygonShapePrefab, transform.position, transform.rotation);
                    if (shapeInstance.TryGetComponent<PolygonCollider2D>(out var polyCollider))
                    {
                        polyCollider.isTrigger = false;
                        Physics2D.OverlapCollider(polyCollider, filter, _hitResults);
                    }
                    Destroy(shapeInstance);
                }
                else
                {
                    Debug.LogError($"Explosion '{_explosionData.name}' is set to CustomPolygon but has no polygonShapePrefab assigned!", _explosionData);
                }
                break;
        }

        foreach (var hit in _hitResults)
        {
            if (hit.CompareTag("Player"))
            {
                // TODO: Apply damage to hull/armor, etc...

                if (hit.attachedRigidbody != null && _explosionData.stages==1)
                {
                    Vector2 direction = (hit.transform.position - transform.position).normalized;
                    float force = _explosionData.explosionForce * multiplier;
                    hit.attachedRigidbody.AddForce(direction * force, ForceMode2D.Impulse);
                }
            }
        }
    }
    [ClientRpc]
    private void InitializeClientVisualsClientRpc(Vector3 shipScale, NetworkObjectReference targetRef)
    {
        _shipLocalScale = shipScale;
        _targetToFollowRef = targetRef;
    }

    // --- NEW CLIENT RPC FOR VISUALS ---
    [ClientRpc]
    private void PlayVisualsClientRpc(float receivedMultiplier, Vector2 randomOffset, float randomZRotation)
    {
        if (_explosionData.explosionEffect == null) return;

        // Use the synchronized random data from the server.
        Vector3 spawnPosition = transform.position + (Vector3)randomOffset;
        Quaternion spawnRotation = Quaternion.Euler(0f, 0f, randomZRotation);

        GameObject explosionVfxInstance = Instantiate(_explosionData.explosionEffect, spawnPosition, spawnRotation);

        if (_explosionData.followDuration > 0 && _targetToFollowRef.TryGet(out NetworkObject targetNetObj))
        {
            if (explosionVfxInstance.TryGetComponent<TargetFollower>(out var follower))
            {
                follower.Initialize(targetNetObj.transform, _explosionData.followDuration, _explosionData.followSpeed);
            }
        }

        if (explosionVfxInstance.TryGetComponent<AutoDestroy>(out var autoDestroy))
        {
            Vector3 targetScale = (_shipLocalScale.x * explosionVfxInstance.transform.localScale) * (_explosionData.explosionVisualScale * receivedMultiplier);
            autoDestroy.Setup(
                targetScale,
                _explosionData.explosionDuration,
                _explosionData.explosionGrowthTime,
                _explosionData.explosionDyingTime,
                _explosionData.explosionDissipateMutliplier,
                _explosionData.shrinkExplosionOnDestroy
            );
        }
    }

    // --- NEW CLIENT RPC FOR LEFTOVERS ---
    [ClientRpc]
    private void SpawnLeftoverVisualsClientRpc(int stageIndex, Vector2 randomOffset)
    {
        if (_explosionData.explosionLeftovers == null) return;

        // Use the synchronized random data from the server.
        Vector3 spawnPosition = transform.position + (Vector3)randomOffset;
        Quaternion randomRot = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)); // Rotation can still be client-side random if you want.

        GameObject leftovers = Instantiate(_explosionData.explosionLeftovers, spawnPosition, randomRot);

        if (_explosionData.followDuration > 0 && _targetToFollowRef.TryGet(out NetworkObject targetNetObj))
        {
            if (leftovers.TryGetComponent<TargetFollower>(out var follower))
            {
                follower.Initialize(targetNetObj.transform, _explosionData.followDuration, _explosionData.followSpeed);
            }
        }

        if (leftovers.TryGetComponent<AutoDestroy>(out var autoDestroy))
        {
            float currentMultiplier = 1f + (stageIndex * _explosionData.stageMultiplier);
            Vector3 targetScale = _shipLocalScale * (_explosionData.effectRadius * currentMultiplier);
            autoDestroy.Setup(
                targetScale,
                _explosionData.effectDuration,
                _explosionData.effectGrowthTime,
                _explosionData.effectDyingTime,
                _explosionData.effectDissipateMutliplier,
                _explosionData.shrinkExplosionOnDestroy
            );
        }
    }
    private void DespawnAndDestroy()
    {
        if (IsServer)
        {
            GetComponent<NetworkObject>().Despawn();
        }
    }
}
