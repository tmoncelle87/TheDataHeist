using UnityEngine;
using TMPro;

public class PotionSelectorManager : MonoBehaviour
{
    public LevelManager levelmanager;
    public TMP_Text doubleCoinsOwnedText;
    public TMP_Text speedSlowOwnedText;
    public TMP_Text shieldOwnedText;

    private void OnEnable()
    {
        UpdatePotionInventory();
    }

    private void UpdatePotionInventory()
    {
        doubleCoinsOwnedText.text = "Owned: " +
            PlayerPrefs.GetInt("DoubleCoins", 0);

        speedSlowOwnedText.text = "Owned: " +
            PlayerPrefs.GetInt("SpeedSlow", 0);

        shieldOwnedText.text = "Owned: " +
            PlayerPrefs.GetInt("Shield", 0);
    }
    public void SelectDoubleCoins()
    {
        if (PlayerPrefs.GetInt("DoubleCoins", 0) <= 0)
            return;

        levelmanager.selectedPotion =
            PlayerController.PotionType.DoubleCoins;

        levelmanager.ShowStory();
    }

    public void SelectSpeedSlow()
    {
        if (PlayerPrefs.GetInt("SpeedSlow", 0) <= 0)
            return;

        levelmanager.selectedPotion =
            PlayerController.PotionType.SpeedSlow;

        levelmanager.ShowStory();
    }

    public void SelectShield()
    {
        if (PlayerPrefs.GetInt("Shield", 0) <= 0)
            return;

        levelmanager.selectedPotion =
            PlayerController.PotionType.Shield;

        levelmanager.ShowStory();
    }

    public void SkipPotion()
    {
        levelmanager.selectedPotion =
            PlayerController.PotionType.None;

        levelmanager.ShowStory();
    }
}