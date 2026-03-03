using UnityEngine;

public class TeleportPad : MonoBehaviour
{
    public Transform teleportTarget;
    public ParticleSystem teleportEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            if (teleportEffect != null)
                teleportEffect.Play();

            player.transform.position = teleportTarget.position;
        }
    }
}