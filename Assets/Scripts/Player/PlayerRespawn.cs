using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    public Vector3 checkpoint;
    float lastHitTime = -10f;
    CharacterController controller;
    PlayerMovement movement;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();
        checkpoint = transform.position;           // start position
    }

    public void SetCheckpoint(Vector3 position)
    {
        checkpoint = position;
    }

    public void Die()
    {
        // Ignore hits in the first second after the last one (one hazard = one life)
        if (Time.time - lastHitTime < 1f) return;
        lastHitTime = Time.time;

        if (!GameManager.Instance.LoseLife()) return;   // no lives left: Lose screen

        controller.enabled = false;                      // required before teleporting
        transform.position = checkpoint;
        controller.enabled = true;
        movement.ResetVelocity();
    }
}