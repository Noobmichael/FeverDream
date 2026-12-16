
using System.Collections;
using UnityEngine;

public class GlassFieldManager : MonoBehaviour
{
    public float rotationNeeded = 720f;
    public float resistance = 0.35f;
    public float followSpeed = 12f;
    public float shakeAngle = 5f;
    public float shakeDuration = 0.12f;
    public float catchUpThreshold = 3f;
    private bool dragging;
    private bool shaking;
    private float previousAngle;
    private float targetRotation;
    private float totalRotation;
    public Transform cameraTransform;
    public float shakeAmount = 0.08f;
    private Vector3 originalCameraPosition;
    public bool canStorm = true;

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

                targetRotation = transform.eulerAngles.z;
            }
        }

        if (Input.GetMouseButtonUp(0))
            dragging = false;

        if (dragging && !shaking)
        {
            Vector2 direction = mouse - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float difference = Mathf.DeltaAngle(previousAngle, angle);
            float resistedDiff = difference * resistance;

            targetRotation += resistedDiff;
            totalRotation += Mathf.Abs(resistedDiff);

            previousAngle = angle;

            if (totalRotation >= rotationNeeded && canStorm)
            {
                totalRotation = 0;
                CreateGlass();
            }
        }

        if (!shaking)
        {
            float difference = Mathf.Abs(
                Mathf.DeltaAngle(transform.eulerAngles.z, targetRotation)
            );

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.Euler(0, 0, targetRotation),
                followSpeed * 100f * Time.deltaTime
            );
        }
    }

        IEnumerator Shake()
    {
        originalCameraPosition = cameraTransform.localPosition;

        float timer = 0f;

        while (timer < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeAmount;
            float y = Random.Range(-1f, 1f) * shakeAmount;

            cameraTransform.localPosition = originalCameraPosition + new Vector3(x, y, 0);

            timer += Time.deltaTime;
            yield return null;
        }

        cameraTransform.localPosition = originalCameraPosition;
    }

    void CreateGlass()
    {
        canStorm = false;

        PlayerManager playerManager = FindFirstObjectByType<PlayerManager>();

        if (playerManager != null)
            playerManager.AddShards(1);
        StartCoroutine(Shake());
        StartCoroutine(cooldown());
    }

    IEnumerator cooldown()
    {
        yield return new WaitForSeconds(0.1f);
        canStorm = true;
    }
}
