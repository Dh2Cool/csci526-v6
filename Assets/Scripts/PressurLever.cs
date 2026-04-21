using UnityEngine;

public class PressureLever : MonoBehaviour
{
    public MovingPlatform targetPlatform;

    [Header("Lever Sprites")]
    public Sprite offSprite;
    public Sprite onSprite;

    [Header("Sprite Position Fix")]
    public Vector3 offPosition;
    public Vector3 onPosition;

    private int objectsOnLever = 0;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = offSprite;
        transform.localPosition = offPosition;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnLever++;
            targetPlatform.SetLowered(true);
            sr.sprite = onSprite;
            transform.localPosition = onPosition;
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
                sr.sprite = offSprite;
                transform.localPosition = offPosition;
            }
        }
    }
}