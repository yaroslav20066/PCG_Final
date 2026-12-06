using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Moving : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float jump_height = 4f;
    private bool can_jump = false;
    [HideInInspector] public bool in_zone = false; 
    [HideInInspector] public string name_zone = "";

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
        Interact(inputActions.FindAction("Interact").WasPressedThisFrame());
    }

    private void FixedUpdate() {
        Move(moveDirection);
    }

    public void Move(Vector2 direction) {
        Vector2 moveVector = (transform.up * direction.y + transform.right * direction.x) 
                         * speed * Time.fixedDeltaTime;
        body.MovePosition(transform.position + (Vector3)moveVector);
    }

    public void Interact(bool isInteract) {
        if (isInteract && in_zone) {
            Invoke("LoadScene", 1.0f);
        }
        
    }
    void LoadScene() {
        SceneManager.LoadScene(name_zone); 
    }
    public void SetZone(bool zone) {
        in_zone = zone;
        text.enabled = zone;
    }

    public void SetNameZone(string algorithm_location) {
        name_zone = algorithm_location;
    }
}
