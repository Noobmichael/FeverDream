using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform Camera;
    public Vector3 offset;
    public Rigidbody2D rb;
    public float speed = 5f;
    public float Verticalspeed = 10f;

    void Update()
    {
        Camera.position = transform.position + offset;

        float moveHoriz = Input.GetAxisRaw("Horizontal");
        float moveVerti = Input.GetAxisRaw("Vertical");

        rb.velocity = new Vector2(moveHoriz*speed, moveVerti*Verticalspeed);
    }
}
