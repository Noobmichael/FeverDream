
using System.Collections;
using UnityEngine;

public class GlassFieldManager : MonoBehaviour
{
    public float rotationNeeded = 720f;

    private bool dragging;
    private float previousAngle;
    private float totalRotation;

    public bool canStorm = true;
    public float resistance = 0.35f;

    void Update()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;

        if (Input.GetMouseButtonDown(0))
        {
            Collider2D hit = Physics2D.OverlapPoint(mouse);

            if (hit != null && hit.transform == transform)
            {
                dragging = true;

                Vector2 direction = mouse - transform.position;

                previousAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            }
        }

        if (Input.GetMouseButtonUp(0))
            dragging = false;

        if (dragging)
        {
            Vector2 direction = mouse - transform.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float difference = Mathf.DeltaAngle(previousAngle, angle);

            float resistedDiff = difference * resistance;
            transform.Rotate(0, 0, resistedDiff);

            totalRotation += Mathf.Abs(resistedDiff);

            previousAngle = angle;

            if (totalRotation >= rotationNeeded && canStorm)
            {
                totalRotation = 0;
                CreateGlass();
            }
        }
    }

    void CreateGlass()
    {
        canStorm = false;

        PlayerManager playerManager = FindFirstObjectByType<PlayerManager>();

        if (playerManager != null)
            playerManager.AddShards(1);

        StartCoroutine(cooldown());
    }

    IEnumerator cooldown()
    {
        yield return new WaitForSeconds(.1f);
        canStorm = true;
    }
}
