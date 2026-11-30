using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float stoppingDistance;
    public float minSpeed = 0.5f;
    public float maxSpeed = 1f;
    public float currentSpeed;
    public float step = 1f;

    public GameObject player;
    private Vector3 dir;

    private Animator animator;
    private Rigidbody rb;
    private Collider col;
    public List<Rigidbody> bodyPartsRb;
    private void Start()
    {
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        animator.SetFloat("Velocity", maxSpeed);
        currentSpeed = maxSpeed;
    }
    private void Update()
    {
        // Rotation
        dir = player.transform.position - transform.position;

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(dir), speedRotation);

        // Movement speed
        if (Vector3.Distance(transform.position, player.transform.position) < 3f)
        {
            currentSpeed = Mathf.Lerp(maxSpeed, minSpeed, step);
            animator.SetFloat("Velocity", currentSpeed);
        }
        else
        {
            currentSpeed = Mathf.Lerp(minSpeed, maxSpeed, step);
            animator.SetFloat("Velocity", currentSpeed);
        }

    }

    public void Kill()
    {
        rb.isKinematic = true;
        animator.enabled = false;
        col.enabled = false;
        foreach (var item in bodyPartsRb)
        {
            item.isKinematic = false;
        }
        Destroy(this);
    }
}
