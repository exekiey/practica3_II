using UnityEngine;

public class Ejercicio2 : MonoBehaviour
{

    Rigidbody rigidbody;

    Material material;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        material = GetComponent<MeshRenderer>().material;
    }


    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.name);
        material.color = Random.ColorHSV();
    }
}
