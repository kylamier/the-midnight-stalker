using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    private float gravity = -9.8f;
    public float jumpHeight = 3f;
    private bool isCrouching = false;
    private Animator animator;

    public Transform eyeTarget;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator not found!");
        }
        else
        {
            Debug.Log("Animator found: " + animator.gameObject.name);
            animator.applyRootMotion = false;
        }
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (animator != null)
        {
            animator.transform.localPosition = Vector3.zero;
        }
    }

    public void ProcessMove(Vector2 input)
    {
        // THIS IS THE FIX - stops error when hiding in locker
        if (!controller.enabled) return;

        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;

        bool isSprinting = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        float currentSpeed = isCrouching ? walkSpeed * 0.5f :
                             (isSprinting ? runSpeed : walkSpeed);

        controller.Move(transform.TransformDirection(moveDirection) * currentSpeed * Time.deltaTime);
        playerVelocity.y += gravity * Time.deltaTime;
        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;
        controller.Move(playerVelocity * Time.deltaTime);

        if (animator != null)
        {
            bool isMoving = input.magnitude > 0.1f;
            bool isRunning = isMoving && isSprinting && !isCrouching;

            animator.SetBool("isWalking", isMoving && !isRunning);
            animator.SetBool("isRunning", isRunning);
            animator.SetBool("isCrouching", isCrouching);
            animator.SetBool("isMoving", isMoving);
        }
    }

    public void Jump()
    {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);
            if (animator != null)
                animator.SetTrigger("Jump");
        }
    }

    public void Crouch()
    {
        isCrouching = !isCrouching;
        if (animator != null)
            animator.SetBool("isCrouching", isCrouching);

        controller.height = isCrouching ? 1f : 2f;
        controller.center = isCrouching ? new Vector3(0, 0.5f, 0) : new Vector3(0, 1f, 0);

        if (eyeTarget != null)
        {
            eyeTarget.localPosition = isCrouching
                ? new Vector3(0, 0.9f, 0)
                : new Vector3(0, 1.7f, 0);
        }
    }
}