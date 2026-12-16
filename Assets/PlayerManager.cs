
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Transform Camera;
    public Vector3 offset;
    public Rigidbody2D rb;
    public float speed = 8f;
    public float Verticalspeed = 10f;
    private float moveHoriz;
    private float moveVerti;
    public float GlassShards = 0f;
    public TextMeshProUGUI shardText;
    public float ShardMultiplier = 1;
    public bool invertControls = false;
    public bool passiveIncome = false;
    public float amountOfIncome = 0;
    public float passiveIncomeCldwn = 1;
    public bool upgradesLoaded = false;
    public float cameraSmoothness = 15f;


    void Update()
    {
        moveHoriz = Input.GetAxisRaw("Horizontal");
        moveVerti = Input.GetAxisRaw("Vertical");

        if (invertControls)
        {
            moveHoriz *= -1;
            moveVerti *= -1;
        }

        rb.velocity = new Vector2(
            moveHoriz * speed,
            moveVerti * Verticalspeed
        );

        shardText.text = GlassShards.ToString("F0");
    }

    void LateUpdate()
    {
        Camera.position = transform.position + offset;
    }

    public void AddShards(float amount)
    {
        if (amount <= 0)
            return;

        GlassShards += amount * ShardMultiplier;
        FindAnyObjectByType<SavingMngr>().SaveGame();
    }

    public bool SpendShards(float amount)
    {
        if (amount <= 0 || GlassShards < amount)
            return false;

        GlassShards -= amount;
        FindAnyObjectByType<SavingMngr>().SaveGame();

        return true;
    }

    public IEnumerator PassiveIncome()
    {
        while (passiveIncome)
        {
            yield return new WaitForSeconds(passiveIncomeCldwn);
            AddShards(amountOfIncome);
        }
    }

    public void EnablePassiveIncome()
    {
        if (!passiveIncome)
        {
            passiveIncome = true;
            StartCoroutine(PassiveIncome());
        }
    }

    public void MakePlayerSmol()
    {
        transform.localScale *= 0.5f;
    }
}
