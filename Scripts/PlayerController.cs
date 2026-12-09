using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool isGroundle = false;

    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;

    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       animator = GetComponent<Animator>();
       animator.SetBool("isGroundle", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
