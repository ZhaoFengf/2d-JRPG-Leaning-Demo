using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler,IPointerMoveHandler
{
    public ItemSO itemSO;
    public TMP_Text itemNmeText;
    public TMP_Text priceText;
    public Image itemImage;

    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopInfo shopInfo;

    public  int price;

    public void Initialized(ItemSO newItemSO, int price)
    {
        itemSO = newItemSO;
        itemImage.sprite = itemSO.icon;
        itemNmeText.text = itemSO.itemName;
        this.price = price;
        priceText.text = price.ToString();
    }

    public void OnBuyButtonClicked()
    {
        shopManager.TryBuyItem(itemSO, price);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        shopInfo.ShowItemInfo(itemSO);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        shopInfo.HideItemInfo();
    }

    void IPointerMoveHandler.OnPointerMove(PointerEventData eventData)
    {
        if(itemSO != null)
        {
            shopInfo.FollowMouse();
        }
    }
}
