using UnityEngine;

// Extra component for enemies that slow the chef on touch (the burger).
// It sits on the prefab next to EnemyMovement / EnemyHealth / EnemyDamage (see the note in EnemyData).
public class EnemySlow : MonoBehaviour
{
    [SerializeField] private float slowMultiplier = 0.5f; // the chef's speed is multiplied by this (0.5 = half speed)
    [SerializeField] private float slowDuration = 2f;     // seconds the slow lasts after the last touch

    // Called by Unity every physics step while this enemy touches another collider
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerStats playerStats))
        {
            playerStats.ApplySlow(slowMultiplier, slowDuration);
        }
    }
}
