using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Knockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private Enemy_Movement enemy_movement;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy_movement = GetComponent<Enemy_Movement>();
    }
    public void Knockback(Transform foreTransform, float knockbackForce, float knockbackTime, float stuTime)
    {
        enemy_movement.ChangeState(EnemyState.KnockBack);
        StartCoroutine(StunTimer(knockbackTime,stuTime));
        Vector2 direction = (foreTransform.position - transform.position).normalized;
        rb.velocity = -direction * knockbackForce;
        Debug.Log("knocking");
    }
    IEnumerator StunTimer(float knockbackTime, float stunTime)
    {
        yield return new WaitForSeconds(knockbackTime);
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        enemy_movement.ChangeState(EnemyState.Idle);
    }
}
