using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class UpgradeOption
{
    [SerializeField] private WeaponBase weapon;

    [SerializeField] private CardType cardType;

    [SerializeField] private string title;
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;
    [SerializeField] private UnityEvent onChosen;

    [SerializeField] private int maxCardLevel = 5;
    private int currentCardLevel = 1;

    private enum CardType
    {
        NewWeapon,
        WeaponUpgrade,
        PassivePlayerUpgrade
    }

    public string Title => title;
    public string Description => description;
    public Sprite Icon => icon;

    public void Apply()
    {
        currentCardLevel += 1;
        onChosen.Invoke();
    }

    public bool IsAvailable()
    {
        if (cardType == CardType.PassivePlayerUpgrade && currentCardLevel <= maxCardLevel)
        {
            return true;
        }
        else if (cardType == CardType.NewWeapon && !weapon.IsOwned())
        {
            return true;
        }
        else if (cardType == CardType.WeaponUpgrade && weapon.IsOwned() && !weapon.IsMaxLevel())
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
