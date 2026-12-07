using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerRespawn player = other.GetComponent<PlayerRespawn>();
        if (player != null)
            player.SetCheckpoint(transform.position + Vector3.up);
    }
}
