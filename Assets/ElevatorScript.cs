
using System.Collections;
using TMPro;
using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public Transform PointA;
    public Transform PointB;
    public Transform PointC;
    public Transform target;
    public float speed = 5f;
    public float waitTime = 2f;
    public TMP_Text distText;
    private bool waiting = false;

    void Start()
    {
        target = PointB;
        
    }

    void Update()
    {
        if (!waiting)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, target.position) < 0.05f)
            {
                StartCoroutine(WaitAtPoint());
            }
        }

        distText.text = "Elevator Distance: " +
            Vector2.Distance(transform.position, PointA.position).ToString("F0");
    }

    IEnumerator WaitAtPoint()
    {
        waiting = true;

        yield return new WaitForSeconds(waitTime);

        if (target == PointA)
        {
            target = PointB;
        }
        else if (target == PointB)
        {
            target = PointC;
        }
        else
        {
            target = PointA;
        }

        waiting = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
