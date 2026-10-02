using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleCarController : MonoBehaviour
{
    public float acceleration = 18f;
    public float maxSpeed = 18f;
    public float reverseSpeed = 7f;
    public float steering = 75f;
    public float drag = 2.5f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = drag;
        rb.angularDamping = 4f;
        rb.centerOfMass = new Vector3(0f, -0.45f, 0f);
    }

    void FixedUpdate()
    {
        if (Keyboard.current == null) return;

        float throttle = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
        float steer = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);

        float speed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float limit = throttle >= 0 ? maxSpeed : reverseSpeed;

        if (Mathf.Abs(speed) < limit || Mathf.Sign(throttle) != Mathf.Sign(speed))
            rb.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);

        float steerFactor = Mathf.Clamp01(Mathf.Abs(speed) / 3f);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, steer * steering * steerFactor * Time.fixedDeltaTime, 0f));

        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }
}
