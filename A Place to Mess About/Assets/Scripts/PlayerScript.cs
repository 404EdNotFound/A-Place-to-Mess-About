using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    // Defines the Input of the Player
    PlayerInput player;
    InputAction move; // Defines the Input action for Moving for the Player
    InputAction jumpAction; // Defines the Input Action for Jumping for the Player

    // Defined Movements for Moving the Character
    [SerializeField] float moveSpeed = 0f;
    [SerializeField] float jump = 5f;

    private bool isOnGround = true;

    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<PlayerInput>(); // Collects the Component of the Player
        move = player.actions.FindAction("Move"); // Finds the Input action of Move
        jumpAction = player.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Ensures that the Character Rigidbody doesn't free fall and remains stable
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        Jump();
    }

    void MovePlayer() {
        Vector2 movementDirection = move.ReadValue<Vector2>(); // Gets the Vector Component of the Player in either X or Y Direction
        Vector3 position = (transform.right * movementDirection.x + transform.forward * movementDirection.y).normalized;
        rb.MovePosition(rb.position + position * moveSpeed * Time.deltaTime); // Moves the Position between the current and the new position
    }

    void Jump()
    {
        if (jumpAction.IsPressed() && isOnGround) {
            rb.AddForce(Vector3.up * jump, ForceMode.Impulse);
            isOnGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        isOnGround = true;
    }
}