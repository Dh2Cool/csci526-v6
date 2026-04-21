using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Floating")]
    public float floatSpeed = 2f;
    public float floatHeight = 0.25f;
    public bool rotate = true;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Floating motion
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

        // Optional rotation
        if (rotate)
            transform.Rotate(0, 0, 50f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.PlayCollectSound(); // ✅ ADD THIS LINE

            CollectibleManager.Instance.CollectItem();
            Destroy(gameObject);
        }
    }
}