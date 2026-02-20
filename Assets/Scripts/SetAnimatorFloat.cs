using UnityEngine;

public class SetAnimatorFloat : MonoBehaviour
{
    private Animator animator;
    public string parameterName;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void SetSpeed(float newSpeed)
    {
        animator.SetFloat(parameterName, newSpeed);
    }
}
