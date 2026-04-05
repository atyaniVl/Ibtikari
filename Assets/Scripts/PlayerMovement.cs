using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement instance;
    PlayerManager playerManager;
    Vector3 MoveDirection;
   public  Transform CameraObj;
    InputManager InputManager;
    Rigidbody RB;
    public float MovementSpeed;

    public float RotationSpeed;
   
    AnimatorManager AnimatorManager;
    public float InAirTimer;
    public float LeapingVelocity;
    public float FallSpeed;
    public LayerMask GroundLayer;
    public float RayCastHeightOffset=0.5f;


    public float GravityIntensity=-15;
    public float JumpHeight = 3;
    public bool IsJumping;
    public bool IsGrounded;
    public bool canMove { set; get; }
    public AudioSource audioSource;
   //PlayerSoundManager soundManager;




    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(instance);
        playerManager = GetComponent<PlayerManager>();
        InputManager = GetComponent<InputManager>();
        RB = GetComponent<Rigidbody>();
       // CameraObj = Camera.main.transform;
        AnimatorManager = GetComponent<AnimatorManager>();
        canMove = true;
       // soundManager=GetComponent<PlayerSoundManager>();
    }
    /*private void HandelMovement()
    {
        if (IsJumping) { return; }

        MoveDirection = CameraObj.forward * InputManager.VerticalInput;//the player move with the direction that camera facing
        MoveDirection += CameraObj.right * InputManager.HorizontalInput;// move left and right
        MoveDirection.Normalize(); // make the direction vector have a lenght=1 
        MoveDirection.y = 0;//  player on ground(do not fly in air)
        MoveDirection *= MovementSpeed;

        Vector3 MovementVelocity = MoveDirection;
        RB.velocity = MovementVelocity;

    }*/


    private float walkSoundCooldown = 0.5f; // Delay between footstep sounds
    private float nextWalkSoundTime = 0;
    private void HandelMovement()
    {
        if (IsJumping) { return; }

        if (CameraObj == null)
        {
            Debug.LogError("CameraObj is not assigned.");
            return;
        }

        if (InputManager == null)
        {
            Debug.LogError("InputManager is not assigned.");
            return;
        }

        if (RB == null)
        {
            Debug.LogError("Rigidbody (RB) is not assigned.");
            return;
        }

        MoveDirection = CameraObj.forward * InputManager.VerticalInput;
        MoveDirection += CameraObj.right * InputManager.HorizontalInput;
        MoveDirection.Normalize();
        MoveDirection.y = 0; // Ensure no upward or downward movement is applied directly
        MoveDirection *= MovementSpeed;

        Vector3 MovementVelocity = MoveDirection;
        MovementVelocity.y = RB.velocity.y; // Preserve the y-axis velocity (gravity/jump velocity)

        RB.velocity = MovementVelocity; // Apply movement only to x and z axes

        // Check if the player is moving
        if (Mathf.Abs(InputManager.VerticalInput) > 0 || Mathf.Abs(InputManager.HorizontalInput) > 0)
        {
            if (Time.time >= nextWalkSoundTime) // Check the cooldown timer
            {
                PlayerSoundManager.instance.PlayWalkSFX();
                nextWalkSoundTime = Time.time + walkSoundCooldown; // Set next play time
            }
        }
    }



    private void HandleRotation()
    {
        if (IsJumping) { return; }
        Vector3 TargetDirection = Vector3.zero;

        TargetDirection = CameraObj.forward * InputManager.VerticalInput;
        TargetDirection += CameraObj.right * InputManager.HorizontalInput;
        TargetDirection.Normalize();
        TargetDirection.y = 0;

        if (TargetDirection == Vector3.zero)
            TargetDirection = transform.forward;
        Quaternion TargetRotation = Quaternion.LookRotation(TargetDirection);
        Quaternion PlayerRotation = Quaternion.Slerp(transform.rotation, TargetRotation, RotationSpeed * Time.deltaTime);// slerp (between a and b)
        transform.rotation = PlayerRotation;


    }
    public void HandleAllMovement()
    {
        if (canMove)
        {
            HandleFalling();
            if (playerManager.IsInteracting) { return; }
            HandelMovement();
        }
        HandleRotation();
    }







     public void HandleJumping()
      {

          if (IsGrounded && !IsJumping && canMove)
          {

              AnimatorManager.animator.SetBool("IsJumping", true);
              AnimatorManager.PLayTargetAnimation("Jump", false);

              float JumpVelocity = Mathf.Sqrt(f: -2 * GravityIntensity * JumpHeight);
              Vector3 PlayerVelocity = MoveDirection;
              PlayerVelocity.y = JumpVelocity;
            RB.velocity = PlayerVelocity;
            PlayerSoundManager.instance.PlayerJumpFX2();
            


          }
      }
   /* public void HandleJumping()
    {
        // Check if the player is grounded and not already jumping
        if (IsGrounded  && !IsJumping )// Uncomment IsJumping if needed
        {
            // Trigger jump animation
            AnimatorManager.animator.SetBool("IsJumping", true);
            AnimatorManager.PLayTargetAnimation("Jump", false);

            // Calculate the upward force for the jump based on gravity and jump height
            float jumpForce = Mathf.Sqrt(2 * JumpHeight * GravityIntensity);

            // Apply the upward force using Rigidbody.AddForce for a smoother jump
            RB.AddForce(Vector3.up* jumpForce, ForceMode.Impulse);

            // Mark as jumping to avoid multiple jumps (optional)
            // IsJumping = true;
        }
    }*/


    /* public void HandleFalling()
       {
           RaycastHit Ray;
           Vector3 RayCastOrigin = transform.position;
           RayCastOrigin.y = RayCastOrigin.y + RayCastHeightOffset;
           if (!IsGrounded && !IsJumping)
           {
               if (!playerManager.IsInteracting)
               {
                   AnimatorManager.PLayTargetAnimation("fall", true);


               }
               InAirTimer += Time.deltaTime;
               RB.AddForce(transform.forward * LeapingVelocity);
               RB.AddForce(-Vector3.up * FallSpeed * InAirTimer);
           }
          if (Physics.SphereCast(RayCastOrigin, 0.2f, -Vector3.up, out Ray, GroundLayer))
           {
               if (!IsGrounded && !playerManager.IsInteracting)
               {
                   AnimatorManager.PLayTargetAnimation("land", true);
               }
               InAirTimer = 0;
               IsGrounded = true;
           }
           else
           {
               IsGrounded=false;
           }

       }*/
    public void HandleFalling()
    {
        RaycastHit Ray;
        Vector3 RayCastOrigin = transform.position + Vector3.up * RayCastHeightOffset;

        // Falling logic
        if (!IsGrounded && !IsJumping)
        {
            if (!playerManager.IsInteracting)
            {
                AnimatorManager.PLayTargetAnimation("fall", true);
            }

            InAirTimer += Time.deltaTime;

            // Apply forward leaping force (if needed), but don't modify y-velocity directly
            RB.AddForce(transform.forward * LeapingVelocity, ForceMode.Acceleration);

            // Let gravity handle the falling on y-axis, avoid adding too much downward force
        }

        // Check if the player is grounded
        if (Physics.SphereCast(RayCastOrigin, 0.2f, Vector3.down, out Ray, GroundLayer))
        {
            if (!IsGrounded && !playerManager.IsInteracting)
            {
                AnimatorManager.PLayTargetAnimation("land", true);
            }

            InAirTimer = 0;
            IsGrounded = true;
            IsJumping = false; // Reset jumping when grounded
        }
        else
        {
            IsGrounded = false;

        }
    }

}
