using System.Collections;
using UnityEngine;

public class Player : Characters
{
    [Tooltip("Tempo de demora para executar novamente")]
    [SerializeField] float attackTime;
    [SerializeField] float jumpTime;

    [Tooltip("Componentes externos")]
    [SerializeField] Transform cameraPos;
    [SerializeField] GameObject AttackPlayer;
    [SerializeField] OnGroundCheck groundCheck;
    private bool isBeingKnockedBack;
    [SerializeField] Restart restart;
    [SerializeField] GameObject restartScreen;
    [SerializeField] Animator animator;


    protected override void Awake()
    {
        base.Awake();
        AttackPlayer.SetActive(false);
        groundCheck = GetComponent<OnGroundCheck>();
        restart = FindAnyObjectByType<Restart>();
        animator = GetComponent<Animator>();
    }

    protected override void Update()
    {
        base.Update();
        Walk();
        CheckControllers();
    }
    protected override void Walk()
    {
        base.Walk();

        if (isBeingKnockedBack)
            return;

        if (!canWalk)
        {
            return;
        }
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraPos.forward.normalized;
        Vector3 right = cameraPos.right.normalized;

        forward.y = 0;
        right.y = 0;

        Vector3 direction = forward * vertical + right * horizontal;


        Vector3 velocity = direction.normalized * speed;

        rb.linearVelocity = new Vector3(velocity.x,rb.linearVelocity.y,velocity.z);

        if ((rb.linearVelocity.x < 0) || (rb.linearVelocity.z < 0))
        {
            animator.SetBool("IsWalking",true);
        }
        if ((rb.linearVelocity.x <= 0) || (rb.linearVelocity.z <= 0))
        {
            animator.SetBool("IsWalking", false);
        }

    }
    private void CheckControllers()
    {
        //Vendo se o Player 
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.Space) && canJump && groundCheck.onGround)
        {
            Jump();
        }
    }

    protected override void Attack()
    {
        base.Attack();
        AttackPlayer.SetActive(true);
        StartCoroutine(AttackCourtine());
    }

    protected override void Jump()
    {
        base.Jump();
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

    }

    private IEnumerator AttackCourtine()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackTime);

        AttackPlayer.SetActive(false);
        canAttack = true;
    }

    public void ReceiveAttack(int damage, Vector3 direction, float force)
    {
        TakeDamage(damage);

        StopCoroutine(nameof(KnockbackCoroutine));

        StartCoroutine(KnockbackCoroutine(direction, force));

        if (life <= 0)
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsAttacking", false);
            animator.SetBool("IsJumping", false);
            animator.SetBool("IsDead", true);
            restartScreen.SetActive(true);
            restart.RestartLevel();
        }
    }

    private IEnumerator KnockbackCoroutine(Vector3 direction, float force)
    {
        isBeingKnockedBack = true;

        direction.y = 0f;
        direction.Normalize();

        float duration = 0.15f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            rb.AddForce(direction * force, ForceMode.Force);

            elapsed += Time.fixedDeltaTime;

            yield return new WaitForFixedUpdate();
        }

        isBeingKnockedBack = false;
    }

    private IEnumerator KnockbackCoroutine()
    {
        yield return new WaitForSeconds(0.35f);

        isBeingKnockedBack = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Box"))
        {
            TakeDamage(1);
        }
    }
}
