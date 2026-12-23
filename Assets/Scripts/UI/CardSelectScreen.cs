using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectScreen : MonoBehaviour
{
    [SerializeField] private GameObject cardsBackground;
    [SerializeField] private PlayerMovement playerMovement;
    private int pendingChoices = 0; // level ups that still wait for a card choice
    private int cardsToRoll;

    [SerializeField] private List<UpgradeOption> upgradeList;
    private UpgradeOption[] upgradesRolled = new UpgradeOption[3];

    [SerializeField] private TextMeshProUGUI[] cardsText;
    [SerializeField] private Image[] cardsIcons;
    [SerializeField] private GameObject[] cards;

    [SerializeField] private UpgradeOption backUpCard; // in case all of the other cards are taken 

    private void HandleCards()
    {
        RollCards();
        ShowCardsText();
    }
    private void RollCards()
    {
        List<UpgradeOption> tempUpgradeList = new List<UpgradeOption>();
        foreach (UpgradeOption upgrade in upgradeList)
        {
            if (upgrade.IsAvailable())
            {
                tempUpgradeList.Add(upgrade);
            }
        }

        if (tempUpgradeList.Count <= 0)
        {
            tempUpgradeList.Add(backUpCard);
        }

        cardsToRoll = Mathf.Min(upgradesRolled.Length, tempUpgradeList.Count);

        for (int i = 0; i < cardsToRoll; i++)
        {
            int indexToPick = Random.Range(0, tempUpgradeList.Count);
            UpgradeOption tempUpgradeOption = tempUpgradeList[indexToPick];
            upgradesRolled[i] = tempUpgradeOption;
            tempUpgradeList.RemoveAt(indexToPick);
        }
    }

    private void ShowCardsText()
    {
        for (int i = 0; i < upgradesRolled.Length; i++)
        {
            if (i < cardsToRoll)
            {
                cards[i].SetActive(true);
                cardsText[i].text = upgradesRolled[i].Title + "\n" + "\n" + upgradesRolled[i].Description;
                cardsIcons[i].sprite = upgradesRolled[i].Icon;
            }
            else
            {
                cards[i].SetActive(false);
            }
            
        }
    }

    // Called by LevelSystem.OnLevelUp, once per level gained
    public void ShowCardScreen()
    {
        HandleCards();

        pendingChoices++;

        Time.timeScale = 0;
        cardsBackground.SetActive(true);
        playerMovement.enabled = false;
    }

    // Called by each card button
    public void OnCardButtonPress(int cardIndex)
    {
        upgradesRolled[cardIndex].Apply();
        BalanceLogger.LogCard(upgradesRolled[cardIndex].Title); // DEBUG: remove together with BalanceLogger
        pendingChoices--;

        // Close the screen only after every pending level up got its card
        if (pendingChoices == 0)
        {
            cardsBackground.SetActive(false);
            Time.timeScale = 1;
            playerMovement.enabled = true;
        }
        else
        {
            HandleCards();
        }
    }
}
