using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SaddleSnap : MonoBehaviour
{
    public Transform saddleSocket;
    private XRGrabInteractable grab;
    public static bool saddlePlaced = false;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SaddleSocket"))
        {
            SnapToDragon();
        }
    }

    void SnapToDragon()
    {
        grab.enabled = false;

        transform.position = saddleSocket.position;
        transform.rotation = saddleSocket.rotation;
        transform.SetParent(saddleSocket);

        saddlePlaced = true;
    }
}
