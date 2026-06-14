using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    public static ShopKeeper currentShopKeeper;
    public static event Action<ShopManager, bool> OnShopStateChanged;
    public ShopManager shopManager;

    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private List<ShopItems> shopWeapons;
    [SerializeField] private List<ShopItems> shopArmour;

    [SerializeField] private Camera shopkeeperCam;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0,0,-1);

    public Animator anim;
    public CanvasGroup shopCanvasGroup;
    private bool playerInRange;
    private bool isShopOpen;

    // Update is called once per frame
    void Update()
    {
        if (playerInRange)
        {
            if(Input.GetButtonDown("Interact"))//b
            {
                if (!isShopOpen)
                {
                    Time.timeScale = 0;
                    currentShopKeeper=this;
                    isShopOpen = true;
                    OnShopStateChanged?.Invoke(shopManager, true);
                    shopCanvasGroup.alpha = 1;
                    shopCanvasGroup.interactable = true;
                    shopCanvasGroup.blocksRaycasts = true;

                    shopkeeperCam.transform.position = transform.position + cameraOffset;
                    shopkeeperCam.gameObject.SetActive(true);

                    OpenItemShop();
                }
                else
                {
                    Time.timeScale = 1;
                    currentShopKeeper = null;
                    isShopOpen = false;
                    OnShopStateChanged?.Invoke(shopManager, false);
                    shopCanvasGroup.alpha = 0;
                    shopCanvasGroup.interactable = false;
                    shopCanvasGroup.blocksRaycasts = false;

                    shopkeeperCam.gameObject.SetActive(false);
                }
            }
        }
    }

    public void OpenItemShop()
    {
        shopManager.PopulateShopIttems(shopItems);
    }

    public void OpenWeaponShop()
    {
        shopManager.PopulateShopIttems(shopWeapons);
    }

    public void OpenArmorShop()
    {
        shopManager.PopulateShopIttems(shopArmour);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", true);
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", false);
            playerInRange = false;
        }
    }
}
