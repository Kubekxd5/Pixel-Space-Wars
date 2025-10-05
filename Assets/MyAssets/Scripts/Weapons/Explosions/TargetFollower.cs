using UnityEngine;

public class TargetFollower : MonoBehaviour
{
    private Transform _target;
    private float _followDuration;
    private float _elapsedTime;
    private float _followSpeed;
    public void Initialize(Transform target, float duration, float followSpeed)
    {
        _target = target;
        _followDuration = duration;
        _elapsedTime =  0;
        _followSpeed= followSpeed;
    }

    private void Update()
    {
        if (_target != null && _elapsedTime < _followDuration)
        {
            _elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(_elapsedTime / _followDuration);
            float easeOut = 1f - t * t;
            float adjustedSpeed = _followSpeed * easeOut;

            transform.position = Vector3.Lerp(
                transform.position,
                _target.position,
                adjustedSpeed * Time.deltaTime
            );
        }
    }
}
