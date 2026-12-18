using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private bool isGroundle = false;

    private float verticalSpeed = 0;

    private float horizontalSpeed = 15;

    private Animator animator;

    private Rigidbody2D rb;

    InputSystemActions playerActions;
    [SerializeField]
    private float jumpSpeed = 15;

    private void Awake()
    {
        playerActions = new InputSystemActions();
        rb = GetComponent<Rigidbody2D>();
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
        bool jumpButtonPressed = playerActions.Player.Jump.IsPressed();
        Debug.Log("Pressed = " + jumpButtonPressed);

        if (jumpButtonPressed)
        {
            rb.linearVelocityY = jumpSpeed;
        }

        Vector2 movement = playerActions.Player.Move.ReadValue<Vector2>();
        float inputX = movement.x;
        rb.linearVelocity = new Vector2(inputX * horizontalSpeed, rb.linearVelocity.y);
        Debug.Log("Movement = " + movement);
    }
}
