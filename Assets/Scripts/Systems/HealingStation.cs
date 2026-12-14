using UnityEngine;

public class HealingStation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer healingStationSr;
    [SerializeField] private Sprite[] healingStationSprites;

    private PlayerHealth playerHealth;
    [SerializeField] private float healPerSecond = 5f;
    [SerializeField] private float maxFood = 90f;
    private float currentFood;

    private void Update()
    {
        CheckHeal();
    }

    private void CheckHeal()
    {
        if (playerHealth != null && currentFood > 0 && !playerHealth.IsMaxHealth())
        {
            playerHealth.Heal(healPerSecond * Time.deltaTime);
            currentFood -= healPerSecond * Time.deltaTime;
            CheckFull();
        }
    }

    private void CheckFull()
    {
        if (currentFood >= maxFood / 2)
        {
            healingStationSr.sprite = healingStationSprites[0];
        }
        else if (currentFood > 0)
        {
            healingStationSr.sprite = healingStationSprites[1];
        }
        else
        {
            healingStationSr.sprite = healingStationSprites[2];
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerHealth playerHealth))
        {
            this.playerHealth = playerHealth;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerHealth playerHealth))
        {
            this.playerHealth = null;
        }
    }

    private void OnEnable()
    {
        currentFood = maxFood;
    }

    // used by BalanceLogger
    public float GetFoodLeft()
    {
        return currentFood;
    }
}
