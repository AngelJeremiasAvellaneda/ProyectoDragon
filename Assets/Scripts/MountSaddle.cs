using UnityEngine;
using Unity.XR.CoreUtils;

public class MountSaddle : MonoBehaviour
{
    private XROrigin xrOrigin;
    public Transform seatPoint; // <- asignar en inspector

    void Start()
    {
        xrOrigin = FindObjectOfType<XROrigin>();
    }

    public void Mount()
    {
        CharacterController cc = xrOrigin.GetComponent<CharacterController>();
        cc.enabled = false;

        // Mover XR Origin al SeatPoint
        xrOrigin.transform.position = seatPoint.position;
        xrOrigin.transform.rotation = seatPoint.rotation;
        xrOrigin.transform.SetParent(seatPoint);

        cc.enabled = true;
    }
}