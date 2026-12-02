using UnityEngine;

public class CounterAttackBoss : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private float knockbackForce = 10f;

    private Boss boss;
    private bool hasHitPlayer;

    private void Awake()
    {
        gameObject.SetActive(false);
        boss = GetComponentInParent<Boss>();
    }

    public void ResetHit()
    {
        hasHitPlayer = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer)
            return;

        Player player = other.GetComponentInParent<Player>();

        if (player == null)
            return;

        Vector3 direction = player.transform.position - boss.transform.position;
        direction.y = 0f;

        player.ReceiveAttack(damage, direction, knockbackForce);

        hasHitPlayer = true;
    }
}
