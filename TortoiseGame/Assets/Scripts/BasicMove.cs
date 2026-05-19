using UnityEngine;
using UnityEngine.InputSystem;

public class BasicMove : MonoBehaviour
{
    Rigidbody2D body;
    public float velocity = 4f; // Lo ponemos como public para poder aumentar la velocity cada vez que conseguimos una setita
    [SerializeField] float jumpForce = 7f;
    bool _jumpRequested;
    InputSystem_Actions _playerInput;
    InputAction _move;
    InputAction _jump;
    Vector2 _inputDir;
    private CheckGround _checkGround;  // ← solo esta declaración

    private void Awake()
    {
        _playerInput = new InputSystem_Actions();
        _playerInput.Enable();
        _move = _playerInput.Player.Move;
        _jump = _playerInput.Player.Jump;
        _jump.performed += OnJump;
    }

    private void OnDestroy()
    {
        _jump.performed -= OnJump;
    }

    void Start()
    {
          // ← nombre consistente
        TryGetComponent<Rigidbody2D>(out body);
        
        _checkGround = GetComponentInChildren<CheckGround>();
        // ← elimina la línea de CheckGrounded que no existe
    }

    void OnJump(InputAction.CallbackContext ctx)
    {
        if (_checkGround != null && _checkGround.isGrounded)  // ← _checkGround, no _groundDetector
            _jumpRequested = true;
    }

    private void Update()
    {
        _inputDir = _move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        body.linearVelocity = new Vector2(_inputDir.x * velocity, body.linearVelocityY);
        if (_jumpRequested)
        {
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            _jumpRequested = false;
        }
        if (velocity >= 22f)
            jumpForce = 12f;
    }
}