using UnityEngine;

public class DragonMountTrigger : MonoBehaviour
{
    public bool saddleColocada = false;
    public MountSaddle mountScript;
    public GameObject botonMontar;

    private bool playerCerca = false;

    void Start()
    {
        botonMontar.SetActive(false);
    }

    void Update()
    {
        if (playerCerca && saddleColocada)
        {
            botonMontar.SetActive(true);
        }
        else
        {
            botonMontar.SetActive(false);
        }
    }

    public void LlamarFuncionMontar()
    {
        if (saddleColocada && playerCerca)
        {
            mountScript.Mount();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCerca = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCerca = false;
        }
    }
}
