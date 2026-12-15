using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Animator), typeof(PlayerInput))]
public class MainPlayerController : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f;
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

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnClick(InputValue value)
    {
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
        // Move relative to the active camera on the XZ plane
        Transform cam = Camera.main != null ? Camera.main.transform : transform;
        Vector3 camForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;

        Vector3 moveDir = (camForward * moveInput.y + camRight * moveInput.x);
        float speed = Mathf.Clamp01(moveDir.magnitude);
        animator.SetFloat("Speed", speed);

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
    }

    private void OnAnimatorMove()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 delta = animator.deltaPosition;
        delta.y += verticalVelocity * Time.deltaTime;
        controller.Move(delta);
    }
}