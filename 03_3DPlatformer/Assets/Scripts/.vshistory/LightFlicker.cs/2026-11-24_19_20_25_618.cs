using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [SerializeField]
    private Light light = null;
    [SerializeField]
    private float minIntensity = 0.8f;
    [SerializeField]
    private float maxIntensity = 1.0f;
    [SerializeField]
    private float flickerRate = 100.0f;
    private float lightRange = 1.0f;
    private float timeUpdate = 0.0f;

    private void Awake()
    {
        lightRange = light.range;
    }

    private void Update()
    {
        timeUpdate += Time.deltaTime;
        float intesnity = (Mathf.Sin(timeUpdate) + 1) * 0.5f;
        maxIntensity = Mathf.Lerp(minIntensity, maxIntensity, intesnity);
        light.intensity = intesnity;
    }
}
