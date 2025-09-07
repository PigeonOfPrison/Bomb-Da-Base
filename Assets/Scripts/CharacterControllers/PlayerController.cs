using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterController2D controller;
    public Animator animator;

    float horizontalMove = 0f;
    float verticalSpeed = 0f;
    public float runSpeed = 40f;
    bool jump = false;
    bool doubleJump = false;
    bool crouch = false;
    bool fall = false;
    bool isGrounded = false;


    void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        if (Input.GetButtonDown("Jump"))
        {
            jump = true;
            animator.SetBool("Jump", true);
        }

        verticalSpeed = controller.GetVerticalVelocity();
        isGrounded = controller.GetGrounded();
        this.doubleJump = controller.doubleJump;

        if (!isGrounded && verticalSpeed < -0.1)
        {
            OnFalling();
        }
        if (doubleJump)
            
        {
            animator.SetBool("Jump", false);
            animator.SetBool("DoubleJump", true);
        }


        animator.SetFloat("HorizontalSpeed", Math.Abs(horizontalMove));
        animator.SetFloat("VerticalSpeed", verticalSpeed);
        
    }

    void FixedUpdate()
    {
        controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        jump = false;

        

    }

    public void OnFalling()
    {
        animator.SetBool("Fall", true);
        animator.SetBool("Jump", false);
    }

    public void OnLanding()
    {
        animator.SetBool("Fall", false);
        animator.SetBool("DoubleJump", false);
    }
}
