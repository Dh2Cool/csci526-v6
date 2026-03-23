using UnityEngine;
using UnityEngine.UI;

public class CloneTimerUI : MonoBehaviour
{
    public Slider slider;
    public Image fillImage;

    private float maxTime;

    public void ShowTimer(float newMaxTime)
    {
        gameObject.SetActive(true);

        maxTime = newMaxTime;
        slider.maxValue = maxTime;
        slider.value = maxTime;

        if (fillImage != null)
        {
            fillImage.color = Color.green;
        }
    }

    public void UpdateTimer(float currentTime)
    {
        float clampedTime = Mathf.Max(0f, currentTime);
        slider.value = clampedTime;

        if (fillImage == null || maxTime <= 0f) return;

        float percent = clampedTime / maxTime;

        if (percent > 0.5f)
            fillImage.color = Color.green;
        else if (percent > 0.25f)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;
    }

    public void HideTimer()
    {
        gameObject.SetActive(false);
    }
}