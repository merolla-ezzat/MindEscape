using UnityEngine;

public class Hazard : MonoBehaviour
{
    public float spinSpeed = 0f;                 // degrees per second (saw). 0 = no spin
    public Vector3 moveOffset = Vector3.zero;    // e.g. (6,0,0) = slide 6 meters to the right
    public float moveSpeed = 0.5f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (spinSpeed != 0f)
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);

        if (moveOffset != Vector3.zero)
        {
            float t = Mathf.PingPong(Time.time * moveSpeed, 1f);   // goes 0 -> 1 -> 0 ...
            transform.position = Vector3.Lerp(startPosition, startPosition + moveOffset, t);
        }
    }

    void OnTriggerEnter(Collider other) { Hit(other); }
    void OnTriggerStay(Collider other) { Hit(other); }

    void Hit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerRespawn player = other.GetComponent<PlayerRespawn>();
        if (player != null) player.Die();
    }
}