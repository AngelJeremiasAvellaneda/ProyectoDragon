using UnityEngine;

public class SocketPainter : MonoBehaviour
{
    public SocketSpawner socketSpawner;
    public void ChangeMaterial(Material newMaterial)
    {
        socketSpawner.CurrentPrefab.GetComponent<MeshRendererReference>().primaryMeshRenderer.material = newMaterial;
    }
}
