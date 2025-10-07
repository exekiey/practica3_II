using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Ejercicio5 : MonoBehaviour
{
    bool xPressed;
    bool waitingForPress = true;
    Rigidbody rb;

    float bottomRange = -10f;
    float topRange = 10f;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (waitingForPress)
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                xPressed = true;
                waitingForPress = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.X))
        {
            waitingForPress = true;
        }

    }

    private void FixedUpdate()
    {
        if (xPressed)
        {
            rb.AddForce(new Vector3(Random.Range(bottomRange, topRange), Random.Range(bottomRange, topRange), Random.Range(bottomRange, topRange)), ForceMode.Impulse);
            xPressed = false;
        }
    }
}
