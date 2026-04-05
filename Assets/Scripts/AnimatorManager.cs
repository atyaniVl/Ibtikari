using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AnimatorManager : MonoBehaviour
{

     public Animator animator;
    int Horizontal;
    int Vertical;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        Horizontal = Animator.StringToHash("Horizontal");
        Vertical=Animator.StringToHash("Vertical");
    }
    public void UpdateAnimatorValue( float HorizontalMovement,float VerticalMovement) {
        animator.SetFloat(Horizontal, HorizontalMovement, 0.1f, Time.deltaTime);
        animator.SetFloat(Vertical,VerticalMovement, 0.01f, Time.deltaTime);
        // damp time(0.1)refers to how long it takes for something to slow down or "dampen" during its transition to a target state


    }
    // play any animation taht we wanted to when called
    public void PLayTargetAnimation(string TargetAnimation ,bool IsInteracting)
    {
        animator.SetBool(" IsInteracting", IsInteracting);
        animator.CrossFade(TargetAnimation, 0.2f);
        //In Unity, cross-fading refers to blending two animations, audio clips, or even scene transitions smoothly
    }
}
