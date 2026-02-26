using UnityEngine;

public class Wind : MonoBehaviour
{
    public WindLift windZone;
    public Spin leftValve;
    public Spin rightValve;

    private int objectsOnButton = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            objectsOnButton++;

            windZone.SetWind(true);
            leftValve.SetSpinning(true);
            rightValve.SetSpinning(true);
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

                windZone.SetWind(false);
                leftValve.SetSpinning(false);
                rightValve.SetSpinning(false);
            }
        }
    }
}