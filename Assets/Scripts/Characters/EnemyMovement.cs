
using UnityEngine;
using System.Collections;

public class EnemyMovement : MonoBehaviour
{
    [Header("Patrulha")]
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] float speed = 3f;
    [SerializeField] float waitTime = 4f;

    private Rigidbody rb;
    private Transform target;
    private bool waiting;

    [Header("Detecção")]
    [SerializeField] float detectionRadius = 8f;

    private Transform player;
    private bool chasing;
    private Coroutine waitCoroutine;

    [Header("Ataque")]
    [SerializeField] int attackDamage = 1;
    [SerializeField] float attackCooldown = 1.5f;
    [SerializeField] float knockbackForce = 5f;

    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        target = pointB;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        chasing = distance <= detectionRadius;

        if (chasing)
        {
            if (waitCoroutine != null)
            {
                StopCoroutine(waitCoroutine);
                waitCoroutine = null;
                waiting = false;
            }

            ChasePlayer();
            return;
        }

        if (waiting)
            return;

        Move();
    }

    private void Move()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= speed * Time.fixedDeltaTime + 0.05f)
        {
            waitCoroutine = StartCoroutine(ChangePoint());
            return;
        }

        direction.Normalize();

        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );
    }

    private IEnumerator ChangePoint()
    {
        waiting = true;

        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );

        yield return new WaitForSeconds(waitTime);

        target = target == pointA ? pointB : pointA;

        waitCoroutine = null;
        waiting = false;
    }

    private void ChasePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        direction.Normalize();

        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );
    }

    private void OnCollisionEnter(Collision collision)
    {
        Player playerScript =
            collision.gameObject.GetComponentInParent<Player>();

        if (playerScript != null)
        {
            AttackPlayer(playerScript);
        }
    }

    private void AttackPlayer(Player playerScript)
    {
        if (Time.time < nextAttackTime)
            return;

        Vector3 direction =
            playerScript.transform.position - transform.position;

        playerScript.ReceiveAttack(
            attackDamage,
            direction,
            knockbackForce
        );

        nextAttackTime = Time.time + attackCooldown;

        Debug.Log("Inimigo atacou o Player!");
    }
}