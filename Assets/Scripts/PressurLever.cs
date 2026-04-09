using UnityEngine;

public class PressureLever : MonoBehaviour
{
    public MovingPlatform targetPlatform;

    [Header("Lever Sprites")]
    public Sprite offSprite;   // upright lever
    public Sprite onSprite;    // pressed / tilted lever

    private int objectsOnLever = 0;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr != null && offSprite != null)
        {
            sr.sprite = offSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnLever++;

            targetPlatform.SetLowered(true);

            if (sr != null && onSprite != null)
            {
                sr.sprite = onSprite;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnLever--;

            if (objectsOnLever <= 0)
            {
                objectsOnLever = 0;
                targetPlatform.SetLowered(false);

                if (sr != null && offSprite != null)
                {
                    sr.sprite = offSprite;
                }
            }
        }
    }
}