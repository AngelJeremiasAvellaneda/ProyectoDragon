using UnityEngine;

public class TriggerDetection : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Objecto"))
        {
            Debug.Log("Trigger by " + other.name);
        }
    }
}
