using UnityEngine;


public class ActivateShop : MonoBehaviour
{
    public ShopManager shopManager;

    public void SetShopItems()
    {
        shopManager.SetShopItems();      
        Destroy(this.gameObject);
    }    
}
