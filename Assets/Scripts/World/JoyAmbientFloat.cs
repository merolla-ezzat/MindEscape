using UnityEngine;

/// <summary>
/// Lightweight ambient floating and gentle rotation for decorative Joy background elements.
/// </summary>
public class JoyAmbientFloat : MonoBehaviour
{
    public float bobAmplitude = 0.6f;
    public float bobSpeed = 0.8f;
    public float phaseOffset = 0f;
    public Vector3 rotateSpeed = new Vector3(0f, 12f, 0f);

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * bobSpeed + phaseOffset) * bobAmplitude;
        transform.localPosition = startPos + new Vector3(0f, yOffset, 0f);

        if (rotateSpeed != Vector3.zero)
            transform.Rotate(rotateSpeed * Time.deltaTime, Space.Self);
    }
}
