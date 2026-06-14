using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldMine : MonoBehaviour
{
    [Header("金矿属性")]
    public int remainingGold = 10;      // 剩余金币数量（攻击次数）
    public int goldPerHit = 2;          // 每次攻击获得金币

    private bool isAlive = true;

    // 攻击时调用这个方法
    public void TakeDamage(int damage)
    {
        if (!isAlive) return;
        // 方式1：使用剩余次数（推荐）
        if (remainingGold > 0)
        {
            // 每次攻击都给金币
            GiveGold(goldPerHit);
            remainingGold-=goldPerHit;

            Debug.Log($"金矿剩余次数: {remainingGold}");

            if (remainingGold <= 0)
            {
                isAlive = false;
                Debug.Log("金矿已摧毁");
                Destroy(gameObject, 0.3f);
            }
        }

    }

    private void GiveGold(int amount)
    {
        // 找到背包管理器并加金币
        IventoryManager inventory = FindObjectOfType<IventoryManager>();
        if (inventory != null)
        {
            inventory.AddGold(amount);
            Debug.Log($"获得 {amount} 金币！");
        }
    }
}