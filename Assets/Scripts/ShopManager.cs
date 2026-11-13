
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject ShopUi;
    public GameObject CharacterPlusPreShopUI;

    void Start()
    {
        ShopUi.gameObject.SetActive(false);
        CharacterPlusPreShopUI.gameObject.SetActive(true);
    }

    public void OpenShop()
    {
        ShopUi.gameObject.SetActive(true);
        CharacterPlusPreShopUI.gameObject.SetActive(false);
    }
}
