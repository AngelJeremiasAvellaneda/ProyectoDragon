using UnityEngine;
using UnityEngine.InputSystem;

public class Body : MonoBehaviour
{
    private Animation anim;

    void Start()
    {
        anim = GetComponent<Animation>();
    }

    void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            anim["Caminar"].speed = 0.5f;
            anim.Play("Caminar");
        }
    }
}