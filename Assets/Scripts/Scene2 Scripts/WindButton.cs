using UnityEngine;

public class WindButton : MonoBehaviour
{
    public WindLift windZone;
    public Spin leftValve;
    public Spin rightValve;
    public FanWindPressureZone pressureZone;

    [Header("Button Behavior")]
    public bool windOnWhenPressed = true;

    private int objectsOnButton = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;

        objectsOnButton++;

        SetState(windOnWhenPressed);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;

        objectsOnButton--;

        if (objectsOnButton <= 0)
        {
            objectsOnButton = 0;
            SetState(!windOnWhenPressed);
        }
    }

    private void SetState(bool windActive)
    {
        windZone.SetWind(windActive);
        leftValve.SetSpinning(windActive);
        rightValve.SetSpinning(windActive);
        pressureZone.SetActiveState(windActive);
    }
}