using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool isGroundle = false;

    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;

    private Animator animator;

    PlayerActions playerActions;

    private void Awake()
    {
        playerActions = new PlayerActions();
    }
    private void OnEnable()
    {
        //Activate the input radings
        playerActions.Enable();
    }
    private void OnDisable()
    {
        Debug.Log("Has sido eliminado");
        playerActions.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       animator = GetComponent<Animator>();
       //animator.SetBool("isGroundle", true);
    }

    // Update is called once per frame
    void Update()
    {
        bool jumpButtonPressed = playerActions.Player.Jump.ReadValue<bool>();
        Debug.Log("Pressed = " + jumpButtonPressed);
    }
}
