using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Moving : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] float speed = 3f;
    private int speed_percent = 0;
    [SerializeField] InputActionAsset inputActions;
    Rigidbody2D body;
    InputAction moveAction;
    InputAction interactAction;
    Enterance_CA_Script portal;
    Vector2 direction;
    public Enterance_CA_Script Portal => portal;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
        moveAction = inputActions.FindAction("Player/Move", true);
        interactAction = inputActions.FindAction("Player/Interact", true);
        if (text != null) text.enabled = false;
    }

    void OnEnable() => inputActions.FindActionMap("Player").Enable();
    void OnDisable() => inputActions.FindActionMap("Player").Disable();

    void Start()
    {
        if (SceneManager.GetActiveScene().name == Items_player.World)
            Items_player.Current.ArriveInWorld(body);
    }

    void Update()
    {
        var run = Items_player.Current;
        if (run.Finished)
        {
            direction = Vector2.zero;
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) run.Restart();
            return;
        }
        direction = moveAction.ReadValue<Vector2>();
        Interact(interactAction.WasPressedThisFrame());


    }

    void FixedUpdate()
    {
        if (!Items_player.Current.Finished) Move(direction);
    }

    public void Move(Vector2 movement)
    {
        Debug.Log(speed - speed * speed_percent / 100);
        body.MovePosition(body.position + Vector2.ClampMagnitude(movement, 1f) * 
            ((speed - speed * speed_percent / 100) * Time.fixedDeltaTime));
    }

    public void Interact(bool pressed)
    {
        if (pressed && portal != null) Items_player.Current.Enter(portal.Destination, body.position);
    }

    public void SetPortal(Enterance_CA_Script value) => portal = value;

    public void SetDebuffSpeed(int percent) {
        speed_percent = percent;
    }
}
