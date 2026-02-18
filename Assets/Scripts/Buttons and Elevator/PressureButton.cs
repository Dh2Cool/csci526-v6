using UnityEngine;

public class PressureButton : MonoBehaviour
{
    public MovingPlatform targetPlatform;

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

            targetPlatform.SetLowered(true);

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
                objectsOnButton = 0;
                targetPlatform.SetLowered(false);
                transform.localScale = originalScale;
            }
        }
    }
}
