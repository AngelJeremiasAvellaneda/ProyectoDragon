using UnityEngine;

public class CollitionDetection : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    { 
        if (collision.gameObject.CompareTag("Objecto"))
        {
            Debug.Log("Colición detectada con " + collision.gameObject.name);
        }
    }
}
