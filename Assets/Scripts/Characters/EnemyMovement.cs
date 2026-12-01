using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Patrulha")]
    public Transform pontoA;
    public Transform pontoB;
    public float speed = 3f;
    public float waitTime = 6f;

    private Rigidbody rb;
    private Transform player;

    private bool goingToB = true;
    private bool chasing = false;
    private bool waiting = false;

    private float waitTimer;


    trabalhando ainda