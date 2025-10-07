using UnityEngine;

public class Ejercicio3 : MonoBehaviour
{
    [SerializeField] Ejercicio3LightChange lightChange;
    [SerializeField] Ejercicio3CharacterChange character;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        lightChange.Change();
        character.Change();

    }

    private void OnTriggerExit(Collider collision)
    {
        lightChange.Unchange();
        character.Unchange();
    }
}
