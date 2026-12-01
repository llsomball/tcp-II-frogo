using UnityEngine;
using System.Collections;

public class Bolha : MonoBehaviour
{
    public float jumpForce = 15f;
    public float respawnTime = 10f;

    private bool used = false;

    private Renderer visual;
    private Collider hitbox;
        
    void Start()
    {
        visual = GetComponent<Renderer>();
        hitbox = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;

        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponentInParent<Rigidbody>();

            if (rb != null)
            {
                used = true;

                rb.linearVelocity = new Vector3(
                    rb.linearVelocity.x,
                    0f,
                    rb.linearVelocity.z
                );

                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

                visual.enabled = false;
                hitbox.enabled = false;

                StartCoroutine(Respawn());
            }
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        visual.enabled = true;
        hitbox.enabled = true;

        used = false;
    }
}