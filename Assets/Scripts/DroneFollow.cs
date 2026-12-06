
using UnityEngine;

public class DroneFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Position")]
    public Vector3 offset = new Vector3(0.8f, 1.5f, -0.8f);

    [Header("Smooth Movement")]
    public float smoothTime = 0.3f;
    public float floatHeight = 0.06f;
    public float floatSpeed = 1.5f;

    [Header("Rotation")]
    public float rotationSpeed = 5f;

    private Vector3 velocity;

    void LateUpdate()
    {
        if (player == null)
            return;

        // Calculate position relative to the player
        Vector3 target =
            player.position +
            player.right * offset.x +
            Vector3.up * offset.y +
            player.forward * offset.z;

        // Floating effect
        target.y += Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        // Smooth movement
        transform.position = Vector3.SmoothDamp(
            transform.position,
            target,
            ref velocity,
            smoothTime
        );

        // Rotate with the player
        Quaternion targetRotation =
            Quaternion.LookRotation(player.forward);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
