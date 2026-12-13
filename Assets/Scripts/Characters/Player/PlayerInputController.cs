using UnityEngine;

public class PlayerInputController : MonoBehaviour
{
    private InputActions inputActions; 
    
    private Vector2 movementInput;
    private bool jumpInput;

    public Vector2 MovementInput => movementInput;
    public bool JumpInput => jumpInput;

    private void Awake()
    {
        inputActions = new InputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Update()
    {
        movementInput = inputActions.Player.Move.ReadValue<Vector2>();
        jumpInput = inputActions.Player.Jump.WasPressedThisFrame();
    }
}
