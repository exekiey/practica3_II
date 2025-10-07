using UnityEngine;

public class Ejercicio3CharacterChange : MonoBehaviour
{
    Color prevColor;
    Material material;
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        prevColor = material.color;
    }

    public void Change()
    {
        material.color = Random.ColorHSV();
    }
    public void Unchange()
    {
        material.color = prevColor;
    }
}
