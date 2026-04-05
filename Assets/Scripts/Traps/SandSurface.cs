using UnityEngine;

public class SandSurface : MonoBehaviour
{
    public float slowMultiplier = 0.5f;

    // When the player enters the sand area
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null && !player.IsOnSand)
        {
            player.SetOnSand(true);

            // Apply the slow down
            player.speedMultiplier = slowMultiplier;

            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.RegisterSandTouch(player.transform.position);
            }
        }
    }

    // When the player leaves the sand area
    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.SetOnSand(false);

            // Reset the speed back to normal
            player.speedMultiplier = 1f;
        }
    }
}