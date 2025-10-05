using System.Collections.Generic;
using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    private float _lifetime = 2f;
    private float _growthTime = 0.2f;
    private float _shrinkTime = 0.2f;
    private float _dissipateRangeMultiplier = 1.5f;
    private OnDestroyType _onDestroyType = OnDestroyType.Shrink;

    private Vector3 _targetScale;
    private float _timer = 0f;
    private bool _isInitialized = false;

    private readonly List<SpriteRenderer> _spriteRenderers = new();
    private readonly List<Color> _originalColors = new();

    public void Setup(Vector3 targetScale, float lifetime, float growthTime, float shrinkTime, float dissipateRange, OnDestroyType destroyType)
    {
        _targetScale = targetScale;
        _lifetime = lifetime;
        _growthTime = growthTime;
        _shrinkTime = shrinkTime;
        _dissipateRangeMultiplier = dissipateRange;
        _onDestroyType = destroyType;

        transform.localScale = Vector3.zero;
        _isInitialized = true;

        // Collect all SpriteRenderers on self + children
        if (_onDestroyType == OnDestroyType.Dissipate)
        {
            _spriteRenderers.Clear();
            _originalColors.Clear();

            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>())
            {
                _spriteRenderers.Add(renderer);
                _originalColors.Add(renderer.color);
            }
        }
    }

    void Update()
    {
        if (!_isInitialized) return;

        _timer += Time.deltaTime;

        // Growth phase
        if (_timer < _growthTime)
        {
            float t = _timer / Mathf.Max(0.01f, _growthTime);
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, t);
        }
        // Hold phase
        else if (_timer < _lifetime)
        {
            transform.localScale = _targetScale;
        }
        // Destroy phase
        else if (_timer < _lifetime + _shrinkTime)
        {
            float t = (_timer - _lifetime) / Mathf.Max(0.01f, _shrinkTime);

            switch (_onDestroyType)
            {
                case OnDestroyType.Shrink:
                    transform.localScale = Vector3.Lerp(_targetScale, Vector3.zero, t);
                    break;

                case OnDestroyType.Dissipate:
                    transform.localScale = Vector3.Lerp(_targetScale, _targetScale * _dissipateRangeMultiplier, t);

                    for (int i = 0; i < _spriteRenderers.Count; i++)
                    {
                        if (_spriteRenderers[i] != null)
                        {
                            Color newColor = _originalColors[i];
                            newColor.a = Mathf.Lerp(_originalColors[i].a, 0f, t);
                            _spriteRenderers[i].color = newColor;
                        }
                    }
                    break;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
