using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// import input system to use action map
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    // define player input class(generated when i am creating action map)
    private PlayerInput _PlayerInput;

    public Vector2 InputMovement;//x,y
    public float HorizontalInput;//x
    public float VerticalInput;//y
   
    PlayerMovement PlayerMovement;
    AnimatorManager AnimatorManager;
    private float _MoveAmount;
    public bool JumpingInput;
    public Vector2 CameraInput;
    public float CameraInputX;
    public float CameraInputY;



    private void Awake()
    {
        AnimatorManager = GetComponent<AnimatorManager>();
        PlayerMovement = GetComponent<PlayerMovement>();
    }
    private void OnEnable()
    {
        if (_PlayerInput == null)
        {

            // initalize the class
            _PlayerInput = new PlayerInput();
            _PlayerInput.PlayerOnFoot.Movement.performed += i => InputMovement = i.ReadValue<Vector2>();
            _PlayerInput.PlayerOnFoot.Jump.performed += i => JumpingInput = true;
            _PlayerInput.PlayerOnFoot.Camera.performed += i => CameraInput = i.ReadValue<Vector2>();
        }
        _PlayerInput.Enable();


    }
    private void OnDisable()
    {
        _PlayerInput.Disable();
    }

    private void HandleMovementInput()
    {
        HorizontalInput = InputMovement.x;
        VerticalInput = InputMovement.y;
        CameraInputX = CameraInput.x;
        CameraInputY = CameraInput.y;
        _MoveAmount = Mathf.Clamp01(Mathf.Abs(HorizontalInput) + Mathf.Abs(VerticalInput));
        AnimatorManager.UpdateAnimatorValue(0, _MoveAmount);

    }
    public void HandleAllInputs()
    {
        HandleMovementInput();
          HandleJumpingInput();
        
    }
    private void HandleJumpingInput()
    {
        if (JumpingInput)
        {

            JumpingInput = false;
            PlayerMovement.HandleJumping();
        }
    }
}
