using UnityEngine;

public class TestBuffScript : MonoBehaviour
{
    public StatusEffects StatusEffects;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SpaceshipController player = collision.gameObject.GetComponent<SpaceshipController>();
            if (player != null && StatusEffects != null)
            {
                player.ApplyStatusEffect(StatusEffects);
                Debug.Log($"Applied status effect: {StatusEffects.statusName} to player.");
            }
            else
            {
                Debug.LogWarning("Player does not have a SpaceshipController or StatusEffects is not assigned.");
            }
        }
    }
}
