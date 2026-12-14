using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HueShift : MonoBehaviour
{
    public Volume volume;
    public float speed = 5f;

    private ColorAdjustments colorAdjustments;
    public bool active = false;

    private float currentHue = 0f;

    void Start()
    {
        volume.profile.TryGet(out colorAdjustments);
    }

    void Update()
    {
        if (active && colorAdjustments != null)
        {
            currentHue += speed * Time.deltaTime;

            if (currentHue > 180f)
                currentHue -= 360f;

            colorAdjustments.hueShift.value = currentHue;
        }
    }

    public void Activate()
    {
        volume.gameObject.SetActive(true);
        active = true;
    }
}