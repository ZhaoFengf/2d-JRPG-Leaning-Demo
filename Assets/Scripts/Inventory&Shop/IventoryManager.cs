using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class IventoryManager : MonoBehaviour
{
    public IventorySlot[] itemSlots;
    public UseItem useItem;
    public int gold;
    public TMP_Text goldText;
    public GameObject lootPrefab;
    public Transform player;


    private void Start()
    {
        foreach(var slot in itemSlots)
        {
            slot.UpdateUI();
        }
    }

    private void OnEnable()
    {
        Loot.OnItemLooted += AddItem;
    }
    private void OnDisable()
    {
        Loot.OnItemLooted -= AddItem;
    }

    public void AddItem(ItemSO itemSO, int quantity)
    {
        if (itemSO.isGold)
        {
            gold += quantity;
            goldText.text = gold.ToString();
            return;
        }
        
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == itemSO && slot.quantity<itemSO.stackSize)
            {
                int availableSpace = itemSO.stackSize - slot.quantity;
                int amountToAdd = Mathf.Min(quantity, availableSpace);

                slot.quantity += amountToAdd;
                quantity -= amountToAdd;

                slot.UpdateUI();

                if(quantity <= 0)
                {
                    return;
                }
            }
        }

        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == null)
            {
                int amountToAdd = Mathf.Min(quantity, itemSO.stackSize);
                slot.itemSO = itemSO;
                slot.quantity = quantity;
                slot.UpdateUI();
                return;
            }
        }
        if(quantity > 0)
        {
            DropLoot(itemSO, quantity);
        }

    }

    private  void DropLoot(ItemSO itemSO, int quantity)
    {
        Debug.Log("背包已满");
        Loot loot =Instantiate(lootPrefab, player.position, Quaternion.identity).GetComponent<Loot>();
        loot.Initialize(itemSO, quantity);
    }



    public void AddGold(int amount)
    {
        gold += amount;
        goldText.text = gold.ToString();
        Debug.Log($"获得 {amount} 金币，当前金币: {gold}");
    }

    public void UseItem(IventorySlot slot)
    {
        if(slot.itemSO!=null && slot.quantity >= 0)
        {
            useItem.ApplyItemEffects(slot.itemSO);
            slot.quantity--;
            if (slot.quantity <= 0)
            {
                slot.itemSO = null;

            }
            slot.UpdateUI();
            //Debug.Log("trying to use item" + slot.itemSO.itemName);
        }
    }

    //这里有一个问题，就是原本的物体是拾取获得2（prefab设置），但丢弃的是1，因此会出现*2的丢弃物品
    public void DropItem(IventorySlot slot)
    {
        DropLoot(slot.itemSO, 1);
        slot.quantity--;
        if (slot.quantity <= 0)
        {
            slot.itemSO = null;  
        }
        slot.UpdateUI();
    }

}
