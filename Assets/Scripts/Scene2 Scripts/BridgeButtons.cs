using UnityEngine;

public class BridgeButtons : MonoBehaviour
{
    public GameObject bridgeGroup;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            bridgeGroup.SetActive(true);
        }
    }
}