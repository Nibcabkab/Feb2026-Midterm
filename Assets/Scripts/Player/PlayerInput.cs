using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerInput : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction interactAction;
    private InputAction primaryShootAction;
    private InputAction secondaryShootAction;

    public Vector2 moveVector { get; private set; }
    public Vector2 lookVector { get; private set; }

    public bool jumpPressed { get; private set; }
    public bool sprintHeld { get; private set; }

    public bool activatePressed { get; private set; }
    public bool primaryShootPressed { get; private set; }
    public bool secondaryShootPressed { get; private set; }

    private bool _clear;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
        jumpAction = InputSystem.actions.FindAction("Jump");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        interactAction = InputSystem.actions.FindAction("Interact");
        primaryShootAction = InputSystem.actions.FindAction("Attack");
        secondaryShootAction = InputSystem.actions.FindAction("SecondaryAttack");
    }

    private void Update()
    {
        ClearInputs();
        if (GameManager.GetInstance().IsInputActive())
        {
            GetInputs();
        }
    }

    private void FixedUpdate()
    {
        _clear = true;
    }

    private void GetInputs()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        lookVector = lookAction.ReadValue<Vector2>();

        jumpPressed = jumpAction.IsPressed();
        sprintHeld = sprintAction.IsPressed();

        activatePressed = interactAction.WasPressedThisFrame();
        primaryShootPressed = primaryShootAction.WasPressedThisFrame();
        secondaryShootPressed = secondaryShootAction.WasPressedThisFrame();
    }

    private void ClearInputs()
    {
        if (!_clear) return;

        sprintHeld = false;
        jumpPressed = false;

        activatePressed = false;
        primaryShootPressed = false;
        secondaryShootPressed = false;
        
        _clear = false;
    }
}
