using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
   InputManager inputManager;
   PlayerMovement playerMovement;
    Animator animator;
    public bool  IsInteracting;
    CameraManager cameraManager;

    [System.Obsolete]
    private void Awake()
    {
        inputManager = GetComponent<InputManager>();    
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        cameraManager = FindObjectOfType<CameraManager>();
    }

    private void Update()
    {
      inputManager.HandleAllInputs();
        
    }
    private void FixedUpdate()
    {
        playerMovement.HandleAllMovement();
        
    }
    private void LateUpdate()
    {
        playerMovement.IsJumping = animator.GetBool("IsJumping");
         animator.SetBool("IsGrounded", playerMovement.IsGrounded);
        IsInteracting = animator.GetBool(" IsInteracting");
        cameraManager.HandleAllCameraMovement();
    }
}
