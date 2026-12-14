using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform Camera;
    public Vector3 offset;
    public Rigidbody2D rb;
    public float speed = 5f;
    public float Verticalspeed = 10f;

    public float GlassShards = 0f;
    public TextMeshProUGUI shardText;
    public float ShardMultiplier = 1;
    public bool invertControls = false;

    void Update()
    {
        Camera.position = transform.position + offset;

        float moveHoriz = Input.GetAxisRaw("Horizontal");
        float moveVerti = Input.GetAxisRaw("Vertical");

        if (invertControls)
        {
            moveHoriz *= -1;
            moveVerti *= -1;
        }

        rb.velocity = new Vector2(moveHoriz*speed, moveVerti*Verticalspeed);

        shardText.text = GlassShards.ToString("F1");
    }

    public void AddShards(float amount)
    {
        GlassShards += amount * ShardMultiplier;
    }
}
