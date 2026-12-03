using UnityEngine;
using UnityEngine.InputSystem;

public class Moving : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jump_height = 4f;
    private bool can_jump = false;

    [SerializeField] private InputActionAsset inputActions;
    private InputAction moveAction;
    private Vector2 moveDirection;
    
    private void Start() {
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
    }

    private void Awake() {
        moveAction = inputActions.FindAction("Move");
    }

    private void OnEnable() {
        inputActions.Enable();
    }

    private void OnDisable() {
        inputActions.Disable();
    }

    private void Update() {
        moveDirection = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate() {
        Move(moveDirection);
    }

    public void Move(Vector2 direction) {
        Vector2 moveVector = (transform.up * direction.y + transform.right * direction.x) 
                         * speed * Time.fixedDeltaTime;
        body.MovePosition(transform.position + (Vector3)moveVector);
    }
}
