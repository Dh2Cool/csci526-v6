using UnityEngine;

public class WindButton : MonoBehaviour
{
    [Header("Wind Systems")]
    public WindLift[] windZones;
    public FanWindPressureZone[] pressureZones;

    [Header("Valves")]
    public Spin[] valves; // both left & right combined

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
        // Wind zones
        foreach (var windZone in windZones)
        {
            if (windZone != null)
                windZone.SetWind(windActive);
        }

        // Valves (spin objects)
        foreach (var valve in valves)
        {
            if (valve != null)
                valve.SetSpinning(windActive);
        }

        // Pressure zones
        foreach (var zone in pressureZones)
        {
            if (zone != null)
                zone.SetActiveState(windActive);
        }
    }
}