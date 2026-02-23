using UnityEngine;

public class GateButton : MonoBehaviour
{
    public VerticalGate targetGate;

    private int objectsOnButton = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objectsOnButton++;

            if (targetGate != null)
                targetGate.SetGateState(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objectsOnButton--;

            if (objectsOnButton <= 0 && targetGate != null)
                targetGate.SetGateState(false);
        }
    }
}