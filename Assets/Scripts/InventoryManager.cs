using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public GameObject gunObject;
    public Image slot2;

    private bool gunActive = false;

    public void ToggleGun()
    {
        gunActive = !gunActive;

        gunObject.SetActive(gunActive);

        if (gunActive)
            slot2.color = Color.yellow;
        else
            slot2.color = Color.white;
    }

    public bool IsGunActive()
    {
        return gunActive;
    }
}
