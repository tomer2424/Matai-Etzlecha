using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount = 10f;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerHealth PlayerHealth))
        {
            PlayerHealth.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
