using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public TogglePlatform[] targetPlatforms;

    private int objectsOnButton = 0;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnButton++;

            SetPlatforms(true);

            transform.localScale = new Vector3(
                originalScale.x,
                originalScale.y * 0.5f,
                originalScale.z
            );
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnButton--;

            if (objectsOnButton <= 0)
            {
                SetPlatforms(false);
                transform.localScale = originalScale;
            }
        }
    }

    private void SetPlatforms(bool state)
    {
        foreach (TogglePlatform platform in targetPlatforms)
        {
            if (platform != null)
                platform.SetActiveState(state);
        }
    }
}