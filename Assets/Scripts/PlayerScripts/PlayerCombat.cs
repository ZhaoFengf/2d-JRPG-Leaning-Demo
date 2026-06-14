using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{

    public Transform attackPoint;

    public LayerMask enemyLayer;
    public LayerMask goldMineLayer;

    public StatsUI statsUI;
    private Vector3 originalPlayerPos;
    

    public Animator anim;
    public float cooldown = 2;
    private float timer;

    private void Update()
    {
        if(timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }

    public void Attack()
    {
        if(timer <= 0)
        {
            anim.SetBool("isAttacking", true);
            
            timer = cooldown;
        }
        
    }

    public void DealDamage()
    {
        StatsManager.Instance.damge += 1;
        statsUI.UpdateDamage();

        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.weaponRange, enemyLayer);
        Collider2D[] goldmines = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.weaponRange, goldMineLayer);
        if (enemies.Length > 0)
        {
            StartCoroutine(ShakePlayer(0.10f, 0.2f));
            enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-StatsManager.Instance.damge);
            enemies[0].GetComponent<Enemy_Knockback>().Knockback(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.knockbackTime, StatsManager.Instance.stunTime);
        }
        if(goldmines.Length > 0) {
            StartCoroutine(ShakePlayer(0.10f, 0.2f));
            goldmines[0].GetComponent<GoldMine>().TakeDamage(StatsManager.Instance.damge);
        }
    }
    
    public void FinishAttack()
    {
        anim.SetBool("isAttacking", false);
    }
    IEnumerator ShakePlayer(float duration, float magnitude)
    {
        originalPlayerPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = originalPlayerPos + new Vector3(x, y, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPlayerPos;
    }
}
    //private void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(attackPoint.position, StatsManager.Instance.weaponRange);
    //}

