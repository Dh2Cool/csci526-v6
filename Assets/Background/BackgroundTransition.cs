using UnityEngine;

public class BackgroundTransition : MonoBehaviour
{
    public Transform player; // optional (not used if using camera)

    public SpriteRenderer bg1;
    public SpriteRenderer bg2;
    public SpriteRenderer bg3;

    public float height1 = 3f;
    public float height2 = 7f;

    public float fadeSpeed = 3f;

    void Update()
    {
        // Use camera height (better than player)
        float y = Camera.main.transform.position.y;

        if (y < height1)
        {
            SetTarget(bg1, 1);
            SetTarget(bg2, 0);
            SetTarget(bg3, 0);
        }
        else if (y < height2)
        {
            SetTarget(bg1, 0);
            SetTarget(bg2, 1);
            SetTarget(bg3, 0);
        }
        else
        {
            SetTarget(bg1, 0);
            SetTarget(bg2, 0);
            SetTarget(bg3, 1);
        }
    }

    void SetTarget(SpriteRenderer sr, float targetAlpha)
    {
        Color c = sr.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * fadeSpeed);
        sr.color = c;
    }
}