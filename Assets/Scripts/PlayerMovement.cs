using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Values")]
    public float MovementSpeed = 5f;


    //components
    private Rigidbody2D _rb2D;
    
    //input fields
    public InputSystem_Actions ISAs;
    private InputAction _move;
    private Vector2 _normalizedDirectionalInput;

    private void Awake()
    {
        ISAs = new InputSystem_Actions();
        _rb2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        MoveCharacter();
    }

    private void MoveCharacter()
    {
        _normalizedDirectionalInput = _move.ReadValue<Vector2>();
        _rb2D.linearVelocity = _normalizedDirectionalInput * MovementSpeed;

    }

    private void OnEnable()
    {
        _move = ISAs.Player.Move;
        _move.Enable();
    }

    private void OnDisable()
    {
        _move.Disable();
    }


}
