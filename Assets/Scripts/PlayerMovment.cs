using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    public float gravity = -20f;
    private float verticalVelocity = 0f;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        transform.Translate(movement * speed * Time.deltaTime);

        verticalVelocity += gravity * Time.deltaTime;

        transform.Translate(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    public void JumpBoost(float force)
    {
        verticalVelocity = force;
    }
}