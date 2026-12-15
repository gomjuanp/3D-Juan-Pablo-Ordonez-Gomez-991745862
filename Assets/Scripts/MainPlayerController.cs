using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Animator), typeof(PlayerInput))]
public class MainPlayerController : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 120f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float raycastDistance = 100f;

    private CharacterController controller;
    private Animator animator;
    private Vector2 moveInput;
    private float verticalVelocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    private void OnDisable()
    {
        moveInput = Vector2.zero;
        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
        }
    }

    public void OnMove(InputValue value)
    {
        if (!isActiveAndEnabled) return;
        moveInput = value.Get<Vector2>();
    }

    public void OnClick(InputValue value)
    {
        if (!isActiveAndEnabled) return;
        if (!value.isPressed || Camera.main == null || Mouse.current == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance))
        {
            ClickableNPC npc = hit.collider.GetComponentInParent<ClickableNPC>();
            if (npc != null)
            {
                npc.RegisterClick();
            }
        }
    }

    private void Update()
    {
        // A/D rotates the player smoothly so the behind-the-back follow camera tracks behind without spinning
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            transform.Rotate(0f, moveInput.x * turnSpeed * Time.deltaTime, 0f);
        }

        // W/S drives Root Motion speed
        float speed = Mathf.Clamp01(Mathf.Abs(moveInput.y));
        animator.SetFloat("Speed", speed);
    }

    private void OnAnimatorMove()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 delta = animator.deltaPosition;
        if (moveInput.y < -0.01f)
        {
            delta.x = -delta.x;
            delta.z = -delta.z;
        }
        delta.y += verticalVelocity * Time.deltaTime;
        controller.Move(delta);
    }
}