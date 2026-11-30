using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;

    private Vector3 dir;
    private void Start()
    {

    }
    void Update()
    {
        dir = InputManager.input.Player.Move.ReadValue<Vector2>();
        dir.z = dir.y;
        dir.y = 0;

        dir = transform.TransformDirection(dir);

        transform.position += dir * speed * Time.deltaTime;
    }
}
