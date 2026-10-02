using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    public float walkSpeed = 4.5f;
    public float sprintSpeed = 7f;
    public float rotationSpeed = 12f;
    public float gravity = -25f;
    public float jumpHeight = 1.2f;
    public Transform cameraTransform;

    CharacterController controller;
    float verticalVelocity;
    bool controlsEnabled = true;

    void Awake() => controller = GetComponent<CharacterController>();

    void Update()
    {
        if (!controlsEnabled) return;

        Vector2 input = Vector2.zero;
        if (Keyboard.current != null)
        {
            input = new Vector2(
                (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
                (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0)
            );
            input = Vector2.ClampMagnitude(input, 1f);
        }

        Vector3 forward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude > 1f) move.Normalize();

        float speed = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
        controller.Move(move * speed * Time.deltaTime);

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && controller.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    public void SetControlEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled) verticalVelocity = 0f;
    }
}
