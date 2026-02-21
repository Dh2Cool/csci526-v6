using UnityEngine;

public class RotateButton : MonoBehaviour
{
    public RotatingPlatform targetPlatform;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            targetPlatform.RotatePlatform();
        }
    }
}