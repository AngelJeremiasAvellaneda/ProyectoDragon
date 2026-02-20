using UnityEngine;

public class InstatiationTriggerBox : MonoBehaviour
{
    public GameObject PrefabToSpawn;
    public Transform SpawnPosition;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(PrefabToSpawn, SpawnPosition.position, SpawnPosition.rotation);
        }
    }
}
