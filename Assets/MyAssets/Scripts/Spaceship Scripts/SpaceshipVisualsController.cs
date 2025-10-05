using System.Collections.Generic;
using UnityEngine;

public class SpaceshipVisualsController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spaceshipRenderer;
    [SerializeField] private PolygonCollider2D polyCollider;
    [SerializeField] private GameObject thrustersParent, leftThrusters, rightThruster;
    [SerializeField] private Color32 primaryCol, secondaryCol;
    public List<TrailRenderer> MainTrails => _mainTrails;
    public SpriteRenderer SpriteRenderer => spaceshipRenderer;

    private readonly List<TrailRenderer> _mainTrails = new();

    private SpaceshipSO _spaceshipData;

    public EngineData EngineData => _spaceshipData.engine;

    public void Initialize(SpaceshipController controller)
    {
        if (controller.Data == null)
        {
            Debug.LogError("SpaceshipController or its Data is null. Visuals cannot be initialized.", this);
            return;
        }

        _spaceshipData = controller.Data;
        primaryCol = controller.FactionData.GetColorPrimary();
        secondaryCol = controller.FactionData.GetColorSecondary();
        ApplySpriteAndScale();
        UpdateColliderToSprite();
        SetupEngineTrails();
        ApplyFactionTheming();
        ApplyBaseMaterial(controller);
    }

    public void DisableEngines()
    {
        foreach (var trail in _mainTrails)
        {
            if (trail != null)
            {
                trail.emitting = false;
            }
        }
    }
    private void ClearExistingTrails()
    {
        if (_mainTrails.Count > 0)
        {
            foreach (var trail in _mainTrails)
            {
                if (trail != null)
                {
                    Destroy(trail.gameObject);
                }
            }
            _mainTrails.Clear();
        }
    }
    private void SetupEngineTrails()
    {
        ClearExistingTrails();

        if (_spaceshipData.engine?.engineTrails == null || thrustersParent == null) return;

        foreach (var trailData in _spaceshipData.engine.engineTrails)
        {
            if (trailData.engineTrailPrefab == null) continue;

            GameObject trailInstance = Instantiate(trailData.engineTrailPrefab, thrustersParent.transform);
            trailInstance.transform.localPosition = trailData.trailLocation;

            if (trailInstance.TryGetComponent<TrailRenderer>(out var trailRenderer))
            {
                trailRenderer.material = trailData.engineTrailMaterial;
                trailRenderer.time = trailData.engineTrailLifetime;
                trailRenderer.startWidth = trailData.engineTrailWidth;
                _mainTrails.Add(trailRenderer);
            }
        }
    }
    private void ApplyFactionTheming()
    {
        foreach (var trail in _mainTrails)
        {
            trail.startColor = secondaryCol;
            trail.endColor = secondaryCol;
        }
    }
    private void ApplyBaseMaterial(SpaceshipController controller)
    {
        if (controller.Materials != null && controller.Materials.Length > 0)
        {
            spaceshipRenderer.material = controller.Materials[0];
        }
    }
    private void ApplySpriteAndScale()
    {
        if (_spaceshipData == null || spaceshipRenderer == null) return;
        spaceshipRenderer.sprite = _spaceshipData.spaceshipSprite;
        spaceshipRenderer.transform.localScale = GetScale(_spaceshipData.shipRatio, _spaceshipData.shipClass, _spaceshipData);
    }

    private void UpdateColliderToSprite()
    {
        if (_spaceshipData.spaceshipSprite == null) return;
        polyCollider.pathCount = 0;
        polyCollider.pathCount = _spaceshipData.spaceshipSprite.GetPhysicsShapeCount();
        for (int i = 0; i < polyCollider.pathCount; i++)
        {
            var path = new List<Vector2>();
            _spaceshipData.spaceshipSprite.GetPhysicsShape(i, path);
            polyCollider.SetPath(i, path.ToArray());
        }
    }

    public static Vector2 GetScale(ShipSilhouette silhouette, ShipClass hullClass, SpaceshipSO spaceshipData)
    {
        Vector2 baseScale = silhouette switch
        {
            // Balanced Profiles
            ShipSilhouette.Standard => Vector2.one,                  // The perfect baseline
            ShipSilhouette.Compact => new Vector2(0.9f, 0.9f),      // Slightly smaller and squatter
            ShipSilhouette.Broad => new Vector2(1.1f, 1.1f),        // Noticeably wider, feels stable and heavy

            // Length-Dominant Profiles
            ShipSilhouette.Elongated => new Vector2(1f, 1.125f),    // Sleek and longer, suggests speed
            ShipSilhouette.Javelin => new Vector2(1.1f, 1.275f),      // The longest profile, clearly an interceptor

            // Width-Dominant Profiles
            ShipSilhouette.Widebody => new Vector2(1.125f, 1f),     // "Flying wing" bomber look
            ShipSilhouette.Massive => new Vector2(1.275f, 1.1f),       // Imposing in both directions

            // Special Profiles - Rely on the sprite art itself
            ShipSilhouette.Exotic => spaceshipData.exoticScale,
            _ => Vector2.one,
        };

        float hullMultiplier = hullClass switch
        {
            ShipClass.Corvette => 1f,   // Significantly smaller
            ShipClass.Frigate => 1.3f,    // Noticeably smaller
            ShipClass.Destroyer => 1.6f,  // The absolute baseline
            ShipClass.Cruiser => 1.9f,   // Clearly larger
            ShipClass.Capital => 2.3f,    // Truly massive
            ShipClass.Exotic => spaceshipData.exoticScale.x,     
            _ => 1f,
        };

        return baseScale * hullMultiplier;
    }
}
