using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChangeEquipment : MonoBehaviour
{
    public PlayerCombat combat;
    public PlayerBow bow;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("ChangeEquipment"))
        {
            //combat.enabled = !combat.enabled;//由于我们技能树是加了一个解锁的，如果直接写了，会导致同开同关
            bow.enabled = !bow.enabled;
        }
    }
}
