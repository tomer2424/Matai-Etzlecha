using UnityEngine;

// Extra component for enemies that slow the chef on touch (the mozzarella).
// It sits on the prefab next to EnemyMovement / EnemyHealth / EnemyDamage.
public class EnemySlow : MonoBehaviour
{
    [SerializeField] private float slowMultiplier = 0.5f; // the chef's speed is multiplied by this (0.5 = half speed)
    [SerializeField] private float slowDuration = 2f;     // seconds the slow lasts after the last touch

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerStats playerStats))
        {
            playerStats.ApplySlow(slowMultiplier, slowDuration);
        }
    }
}
