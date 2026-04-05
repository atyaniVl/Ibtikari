using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController _Controller;
    private Vector3 _PlayerVelocity;
    [SerializeField] private float PlayerSpeed;
    private bool _IsGrounded;
    public float Gravity;
    public float JumpHeight;
   // private Quaternion targetRotation;


    void Start()
    {
        _Controller = GetComponent<CharacterController>();
       // targetRotation = transform.rotation;
    }


    void Update()
    {
        _IsGrounded = _Controller.isGrounded;
       // transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 360 * Time.deltaTime);
    }
    // recive the inputs from InputManager script and apply them to the character controller
    public void MoveProcess(Vector2 Input)
    {
        Vector3 MoveDirection = Vector3.zero;
        MoveDirection.x = Input.x;
        // convert vertical move to forward and backward
        MoveDirection.z = Input.y;
      /*  if (Input.y < 0) // Moving backward
        {
            targetRotation = Quaternion.Euler(0, 180, 0);  // Rotate 180 degrees
        }
        else if (Input.y > 0) // Moving forward
        {
            targetRotation = Quaternion.Euler(0, 0, 0);  // Reset to initial rotation (facing forward)
        }*/
        _Controller.Move(transform.TransformDirection(MoveDirection * PlayerSpeed * Time.deltaTime));
        //apply gravity
        _PlayerVelocity.y += Gravity * Time.deltaTime;

        if(_IsGrounded && _PlayerVelocity.y <0) {
            _PlayerVelocity.y = -3;
        }
        //apply move
        _Controller.Move(_PlayerVelocity * Time.deltaTime);
     // Debug.Log(_PlayerVelocity.y);
    }

    public void Jump() { 
    
        if(_IsGrounded)
        {
            _PlayerVelocity.y = Mathf.Sqrt(JumpHeight * Gravity * -3);
        }
    
    
    }
}