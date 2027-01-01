using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // Default move speed and "focus" speed (i.e. speed while shift is held)
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField, Range(0f, 1f)] private float shiftSpeedMultiplier = 0.5f;

    private Rigidbody2D rb;
    private InputAction moveAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        moveAction = new InputAction(
            name: "Move",
            type: InputActionType.Value
        );

        // WASD controls
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        // Arrow keys controls
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
    }

    private void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>().normalized;

        // Reduce movement speed while shift is held
        bool shiftHeld = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        float speed = moveSpeed * (shiftHeld ? shiftSpeedMultiplier : 1f);

        rb.linearVelocity = input * speed;
    }
}
