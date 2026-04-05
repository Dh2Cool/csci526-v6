using UnityEngine;

public class IceSurface : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.collider.GetComponent<PlayerController>();
        if (player != null && !player.IsOnIce)
        {
            player.SetOnIce(true);

            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.RegisterIceTouch(player.transform.position);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        PlayerController player = collision.collider.GetComponent<PlayerController>();
        if (player != null)
        {
            player.SetOnIce(false);
        }
    }
}