using Unity.VisualScripting;
using UnityEngine;

public class ShockWaveDamage : MonoBehaviour
{
    [SerializeField] private float expansionSpeed = 5f;
    [SerializeField] private float maxSize = 10f;
    [SerializeField] private float playerHeight = 1.5f;

    private void Update()
    {
        Vector3 scale = transform.localScale;

        scale.x += expansionSpeed * Time.deltaTime;
        scale.z += expansionSpeed * Time.deltaTime;

        transform.localScale = scale;

        if (scale.x >= maxSize)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (player != null && player.transform.position.y <= playerHeight)
            {
                player.TakeDamage(1);
            }
        }
    }
}
