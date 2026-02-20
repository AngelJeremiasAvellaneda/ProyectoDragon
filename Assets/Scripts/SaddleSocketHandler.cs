using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SaddleSocketHandler : MonoBehaviour
{
    public DragonMountTrigger dragonMountTrigger; // arrastrar MountTrigger aquí

    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor socket;

    void Awake()
    {
        socket = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor>();
    }

    void OnEnable()
    {
        socket.selectEntered.AddListener(OnSaddlePlaced);
    }

    void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnSaddlePlaced);
    }

    private void OnSaddlePlaced(SelectEnterEventArgs args)
    {
        GameObject montura = args.interactableObject.transform.gameObject;

        MountSaddle mount = montura.GetComponentInChildren<MountSaddle>();
        if (mount == null)
        {
            Debug.LogError("❌ No se encontró MountSaddle en la montura! Revisa SeatPoint y el script MountSaddle.");
            return;
        }

        if (dragonMountTrigger == null)
        {
            Debug.LogError("❌ DragonMountTrigger no está asignado en SaddleSocketHandler!");
            return;
        }

        dragonMountTrigger.mountScript = mount;
        dragonMountTrigger.saddleColocada = true;

        Debug.Log("✅ Montura colocada correctamente 🐉");
    }
}