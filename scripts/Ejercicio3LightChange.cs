using UnityEngine;

public class Ejercicio3LightChange : MonoBehaviour
{

    Light light;
    Color prevColor;
    float prevIntensity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light = GetComponent<Light>();
        prevColor = light.color;
        prevIntensity = light.intensity;
    }
    public void Change()
    {
        light.color = Random.ColorHSV();
        light.intensity = 1f;
    }

    public void Unchange()
    {
        light.color = prevColor;
        light.intensity = prevIntensity;
    }
}
