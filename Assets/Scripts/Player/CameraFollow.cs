
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 6f;
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 60f;
    public Vector3 focusOffset = new Vector3(0, 1.6f, 0);
    public LayerMask obstacleMask = ~0;

    float yaw;
    float pitch = 20f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("Camera Target is missing!");
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (Time.timeScale > 0)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 focus = target.position + focusOffset;
        Vector3 position = focus - rotation * Vector3.forward * distance;

        RaycastHit hit;

        if (Physics.Linecast(focus, position, out hit, obstacleMask, QueryTriggerInteraction.Ignore))
            position = hit.point + hit.normal * 0.2f;

        transform.position = position;
        transform.rotation = rotation;
    }
}
