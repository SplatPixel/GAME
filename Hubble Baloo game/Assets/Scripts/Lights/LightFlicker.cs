using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlicker: MonoBehaviour
{
    private Light2D light;

    public float minIntensity = 0.02f;
    public float maxIntensity = 1f;
    public float flickerSpeed = 0.1f;
    private void Start()
    {
        light = GetComponent<Light2D>();
        InvokeRepeating("Flicker", 0f, flickerSpeed);
    }

    private void Flicker()
    {
        float randomIntensity = Random.Range(minIntensity, maxIntensity);
        light.intensity = randomIntensity;
    }
}
