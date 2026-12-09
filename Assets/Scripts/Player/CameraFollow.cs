using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // the Player
    public float distance = 6f;
    public float height = 1.8f;
    public float sensitivity = 3f;
    public float minPitch = -10f;
    public float maxPitch = 60f;

    float yaw = 90f;
    float pitch = 20f;

    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;   // do not rotate while paused

        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        Vector3 desired = focus - rotation * Vector3.forward * distance;

        transform.position = desired;
        transform.rotation = Quaternion.LookRotation(focus - desired);
    }
}