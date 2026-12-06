using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public Transform cam;            // drag the Main Camera here

    CharacterController controller;
    Vector3 velocity;                // only the vertical part is used

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        bool grounded = controller.isGrounded;   // result of LAST frame's Move

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Move relative to where the camera looks (ignore its tilt)
        Vector3 forward = cam.forward; forward.y = 0f; forward.Normalize();
        Vector3 right = cam.right; right.y = 0f; right.Normalize();
        Vector3 move = (forward * v + right * h).normalized;

        // Turn the character toward the movement direction
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 15f * Time.deltaTime);
        }

        // Gravity and jump
        if (grounded && velocity.y < 0f) velocity.y = -2f;
        if (grounded && Input.GetButtonDown("Jump"))
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        // ONE Move call per frame
        controller.Move((move * speed + Vector3.up * velocity.y) * Time.deltaTime);
    }

    // Called after respawn so the player does not keep the falling speed
    public void ResetVelocity()
    {
        velocity = Vector3.zero;
    }
}