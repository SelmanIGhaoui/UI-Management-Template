using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private PlayerInput input;
    private CapsuleCollider2D col;
    private Rigidbody2D rb;
    private Animator animator;

    private InputAction move;
    private InputAction jump;
    private InputAction attack;

    private Vector2 movDir;
    private bool isAttacking;
    private bool isHurt;
    private bool controlsLocked;

    [SerializeField] private float speed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private BoxCollider2D attackHitbox;
    [SerializeField] private int maxHP;
    private int hp;

    private void Start()
    {
        input = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();
        animator = GetComponent<Animator>();

        move = input.actions.FindAction("Move");
        jump = input.actions.FindAction("Jump");
        attack = input.actions.FindAction("Attack");

        jump.started += Jump;
        attack.started += Attack;

        attackHitbox.gameObject.SetActive(false);

        hp = maxHP;
        GameEvents.Instance.PlayerDamaged(hp, maxHP);


    }

    private void Update()
    {
        movDir = move.ReadValue<Vector2>();
        animator.SetBool("Grounded", IsGrounded());
        controlsLocked = isAttacking || isHurt;
    }

    private void FixedUpdate()
    {
        animator.SetFloat("AirSpeedY", rb.linearVelocityY);

        if (controlsLocked)
        {
            if (isAttacking)
            {
                rb.linearVelocityX = 0;
            }
            return;
        }

        rb.linearVelocityX = movDir.x * speed;

        if (movDir.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (movDir.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (rb.linearVelocityX != 0)
        {
            animator.SetInteger("AnimState", 1);
        }
        else
        {
            animator.SetInteger("AnimState", 0);
        }

    }

    private void Jump(InputAction.CallbackContext context)
    {
        if (IsGrounded() && !controlsLocked)
        {
            rb.linearVelocityY = jumpHeight;
            animator.SetTrigger("Jump");
        }
    }

    private void Attack(InputAction.CallbackContext context)
    {
        if (IsGrounded() && !controlsLocked)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    public void GetHurt()
    {
        hp -= 5;

        if (hp <= 0)
        {
            hp = 0;
            //DESTH CODE HERE
        }

        GameEvents.Instance.PlayerDamaged(hp, maxHP);

        if (!controlsLocked)
        {
            StartCoroutine(HurtRoutine());
        }
    }

    private bool IsGrounded()
    {
        float length = 0.1f;
        var hit = Physics2D.Raycast(transform.position, Vector2.down, length, LayerMask.GetMask("Ground"));

        if (hit)
        {
            Debug.DrawRay(transform.position, Vector2.down * length, Color.red);
            return true;
        }
        else
        {
            Debug.DrawRay(transform.position, Vector2.down * length, Color.green);
            return false;
        }
    }

    private IEnumerator HurtRoutine()
    {
        animator.SetTrigger("Hurt");
        isHurt = true;
        rb.linearVelocity = new Vector2(-3f * transform.localScale.x, 3f);

        yield return new WaitForSecondsRealtime(0.4f);

        isHurt = false;
    }

    private IEnumerator AttackRoutine()
    {
        animator.SetTrigger("Attack1");
        attackHitbox.gameObject.SetActive(true);
        isAttacking = true;

        yield return new WaitForSecondsRealtime(0.4f);

        attackHitbox.gameObject.SetActive(false);
        isAttacking = false;
    }


}
