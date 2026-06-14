using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBow : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject arrowPrefab;
    private Vector2 aimDireection = Vector2.right;
    public float shootCooldown = .5f;
    private float shootTimer;
    public Animator anim;
    public PlayerMovement move;


    
    void Update()
    {
        shootTimer -= Time.deltaTime;
        HandleAiming();
        if (Input.GetButtonDown("Shoot") && shootTimer <=0)
        {
            move.isShooting = true;
            anim.SetBool("isShooting", true);
        }
    }

    private void OnEnable()
    {
        anim.SetLayerWeight(0, 0);
        anim.SetLayerWeight(1, 1);
    }

    private void OnDisable()
    {
        anim.SetLayerWeight(0, 1);
        anim.SetLayerWeight(1, 0);
    }

    private void HandleAiming()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        if(horizontal !=0 || vertical != 0)
        {
            aimDireection = new Vector2(horizontal, vertical).normalized;
            anim.SetFloat("aimX", aimDireection.x);
            anim.SetFloat("aimY", aimDireection.y);
        }

    }


    public void Shoot()
    {
        if(shootTimer <= 0)
        {
            Arrow arrow = Instantiate(arrowPrefab, launchPoint.position, Quaternion.identity).GetComponent<Arrow>();
            arrow.dircetion = aimDireection;
            shootTimer = shootCooldown;
        }
        move.isShooting = false;
        anim.SetBool("isShooting", false);
    }
}
