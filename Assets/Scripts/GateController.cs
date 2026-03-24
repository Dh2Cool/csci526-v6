using UnityEngine;

public class GateController : MonoBehaviour
{
    [Header("Gate Settings")]
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    private bool isOpening = false;
    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = transform.position + Vector3.up * moveDistance;
    }

    void Update()
    {
        if (!isOpening) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player == null) return;

        if (CollectibleManager.Instance != null && CollectibleManager.Instance.hasKey)
        {
            isOpening = true;
        }
        else
        {
            Debug.Log("Need key to open gate!");
        }
    }
}