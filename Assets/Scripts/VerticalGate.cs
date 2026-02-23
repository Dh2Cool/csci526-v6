using UnityEngine;

public class VerticalGate : MonoBehaviour
{
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 endPos;
    private bool isOpen = false;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + Vector3.up * moveDistance;
    }

    void Update()
    {
        Vector3 target = isOpen ? endPos : startPos;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );
    }

    public void SetGateState(bool open)
    {
        isOpen = open;
    }
}