using UnityEngine;

public class Ejercicio3B : MonoBehaviour
{
    [SerializeField] float daño;
    BoxCollider collider;

    bool isColliding;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<BoxCollider>();
    }

    private void Update()
    {
        if (isColliding)
        {
            daño += Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        isColliding = true;
    }
    private void OnTriggerExit(Collider other)
    {
        isColliding = false;
    }


}
