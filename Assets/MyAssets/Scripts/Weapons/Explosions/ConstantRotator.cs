using System.Collections;
using UnityEngine;

public class ConstantRotator : MonoBehaviour
{
    [SerializeField] private float speed = 30f;

    private void Start()
    {
        StartCoroutine(StartRotation());
    }

    private IEnumerator StartRotation()
    {
        while (true)
        {
            transform.Rotate(0, 0, speed * Time.deltaTime);
            yield return null;
        }
    }
}
