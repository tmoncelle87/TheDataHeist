using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    private const string TOTAL_SCORE_KEY = "TotalScore";
    public TMP_Text totalCoinsText;
    public int doubleCoinsPrice = 100;
    public int speedSlowPrice = 200;
    public int shieldPrice = 300;
    public GameObject ShopUi;
    public GameObject CharacterPlusPreShopUI;
    public TMP_Text doubleCoinsQuantityText;
    public TMP_Text speedSlowQuantityText;
    public TMP_Text shieldQuantityText;

    void Start()
    {
        UpdateCoinDisplay();
    }

    public void OpenShop()
    {
        Debug.Log("OpenShop called!");
        ShopUi.SetActive(true);
        CharacterPlusPreShopUI.SetActive(false);
        UpdateCoinDisplay();
        UpdateInventoryDisplay();
    }
    public void UpdateCoinDisplay()
    {
        
        int totalCoins = PlayerController.GetTotalScore();
        totalCoinsText.text = totalCoins.ToString();
    }

    private bool PurchaseItem(string itemKey, int price)
    {
       
        int totalCoins = PlayerController.GetTotalScore();

        //Checks if the player can afford the item
        if (totalCoins < price)
        {
            Debug.Log("Not enough coins!");
            return false;
        }

        
        totalCoins -= price;

        int itemQuantity = PlayerPrefs.GetInt(itemKey, 0);
        itemQuantity++;

        //Saves the updated balance and item quantity.
        PlayerPrefs.SetInt(TOTAL_SCORE_KEY, totalCoins);
        PlayerPrefs.SetInt(itemKey, itemQuantity);
        PlayerPrefs.Save();

      
        UpdateCoinDisplay();
        UpdateInventoryDisplay();
        Debug.Log("Purchase successful!");
        return true;
    }

    //Displays the quantity owned for each potion.
    public void UpdateInventoryDisplay()
    {
        doubleCoinsQuantityText.text =
            "Owned: " + PlayerPrefs.GetInt("DoubleCoins", 0).ToString();

        speedSlowQuantityText.text =
            "Owned: " + PlayerPrefs.GetInt("SpeedSlow", 0).ToString();

        shieldQuantityText.text =
            "Owned: " + PlayerPrefs.GetInt("Shield", 0).ToString();
    }

    public void BuyDoubleCoins()
    {
        PurchaseItem("DoubleCoins", doubleCoinsPrice);
    }

    public void BuySpeedSlow()
    {
        PurchaseItem("SpeedSlow", speedSlowPrice);
    }

    public void BuyShield()
    {
        PurchaseItem("Shield", shieldPrice);
    }
}
