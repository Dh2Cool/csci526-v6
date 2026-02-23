using UnityEngine;

public class KeyFollow : MonoBehaviour
{
    public Transform player;
    public float hoverHeight = 2f;
    public float floatSpeed = 2f;
    public float floatAmount = 0.2f;

    void Update()
    {
        if (player == null) return;

        // Floating effect
        float yOffset = hoverHeight + Mathf.Sin(Time.time * floatSpeed) * floatAmount;

        transform.position = player.position + new Vector3(0, yOffset, 0);
    }
}