using UnityEngine;

public class LaunchButton : MonoBehaviour
{
    public LaunchPad launcher;
    private bool pressed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (pressed) return;

        if (other.GetComponent<PlayerController>() != null)
        {
            pressed = true;
            launcher.Activate();
        }
    }
}