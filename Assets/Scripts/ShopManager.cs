
using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public TMP_Text totalCoinsText;
    public GameObject ShopUi;
    public GameObject CharacterPlusPreShopUI;

    void Start()
    {
        ShopUi.gameObject.SetActive(false);
        CharacterPlusPreShopUI.gameObject.SetActive(true);
        UpdateCoinDisplay();
    }

    public void OpenShop()
    {
        ShopUi.gameObject.SetActive(true);
        CharacterPlusPreShopUI.gameObject.SetActive(false);
    }
    public void UpdateCoinDisplay()
    {
        // Gets the saved score from PlayerController
        int totalCoins = PlayerController.GetTotalScore();

        // Displays the player's total coins
        totalCoinsText.text = totalCoins.ToString();
    }
}
