using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SocketSpawner : MonoBehaviour
{
    public Transform SpawnPosition;
    public GameObject CurrentPrefab;
    public void SpawnPrebaf(GameObject PrefabToSpawn){
        if (CurrentPrefab != null)
        {
            Destroy(CurrentPrefab);
        }
        Debug.Log("Instanciando objeto");
        CurrentPrefab = Instantiate(PrefabToSpawn, SpawnPosition.position, SpawnPosition.rotation);
    }
    public void Release()
    {
        CurrentPrefab = null;
    }
    public void Register(SelectEnterEventArgs args)
    {
        CurrentPrefab = args.interactableObject.transform.gameObject;
    }

}
