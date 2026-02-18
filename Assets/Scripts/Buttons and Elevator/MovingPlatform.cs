using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 raisedPosition;
    public Vector3 loweredPosition;
    public float moveSpeed = 3f;

    private bool isLowered = false;

    void Update()
    {
        Vector3 target = isLowered ? loweredPosition : raisedPosition;
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * moveSpeed);
    }

    public void SetLowered(bool state)
    {
        isLowered = state;
    }
}
