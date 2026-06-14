using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class NPCWander : MonoBehaviour
{
    [Header("wander area")]
    public float wanderWidth = 5;
    public float wanderHeight = 5;
    public float speed = 2;
    public float pauseDuration = 1;

    public Vector2 straightPosition;
    public Vector2 target;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isPaused = false;


    private void Awake()
    {
        rb= GetComponent<Rigidbody2D>();
        anim=GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (isPaused)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            StartCoroutine(PauseAndPickNewDestination());
        }

        Move();
    }

    private void OnEnable()
    {
        StartCoroutine(PauseAndPickNewDestination());
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(straightPosition, new Vector3(wanderWidth, wanderHeight, 0));
    }

    IEnumerator PauseAndPickNewDestination()
    {
        isPaused = true;
        anim.Play("Idle");
        yield return new WaitForSeconds(pauseDuration);
        target = GetRandomTraget();
        isPaused = false;
        anim.Play("Walk");
    }

    private void Move()
    {
        Vector2 dircetion = (target - (Vector2)transform.position).normalized;
        if(dircetion.x >0 && transform.localScale.x < 0 || dircetion.x < 0 && transform.localScale.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
        rb.velocity = dircetion * speed;
    }

    private Vector2  GetRandomTraget()
    {
        float halfwidth = wanderWidth / 2;
        float halfheight = wanderHeight / 2;
        int edge = Random.Range(0, 4);

        return edge switch
        {
            0 => new Vector2(straightPosition.x - halfwidth, Random.Range(straightPosition.y - halfheight, straightPosition.y + halfheight)),//left
            1 => new Vector2(straightPosition.x + halfwidth, Random.Range(straightPosition.y - halfheight, straightPosition.y + halfheight)),//right
            2 => new Vector2(Random.Range(straightPosition.x - halfwidth, straightPosition.x + halfwidth), straightPosition.y - halfheight),//buttom
            _ => new Vector2(Random.Range(straightPosition.x - halfwidth, straightPosition.x + halfwidth), straightPosition.y + halfheight),//top
        };
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        StartCoroutine(PauseAndPickNewDestination());
    }
}
