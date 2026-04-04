using UnityEngine;

public class TogglePlatform : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(false);
    }

    public void SetActiveState(bool state)
    {
        gameObject.SetActive(state);
    }
}