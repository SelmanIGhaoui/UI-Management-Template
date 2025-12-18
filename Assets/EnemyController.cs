using System;
using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject projectileSpawnPoint;
    [SerializeField] private GameObject projectilePrefab;

    [SerializeField] private int hp;
    [SerializeField] private float attackCooldown;

    private Animator animator;

    private float attackTimer;
    private bool isDead = false;


    void Start()
    {
        animator = GetComponent<Animator>();
        attackTimer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        attackTimer += Time.deltaTime;
        
        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            Attack();
        }
    }

    private void Attack()
    {
        StartCoroutine(AttackRoutine());
    }

    private void GetHurt()
    {
        
        hp -= 1;
        if (hp <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }
    }

    private void Die()
    {
        if (!isDead)
        {
            isDead = true;
            StartCoroutine(DeathRoutine());
        }
        
    }

    private IEnumerator AttackRoutine()
    {
        animator.SetTrigger("Attack");
        yield return new WaitForSecondsRealtime(0.2f);
        Instantiate(projectilePrefab, projectileSpawnPoint.transform.position, Quaternion.identity);
    }

    private IEnumerator DeathRoutine()
    {
        animator.SetTrigger("Death");
        attackTimer = 0f;


        yield return new WaitForSecondsRealtime(1f);

        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("HitBox"))
        {
            GetHurt();
        }
    }


}
