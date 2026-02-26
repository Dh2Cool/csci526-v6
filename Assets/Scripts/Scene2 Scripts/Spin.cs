using UnityEngine;

public class Spin : MonoBehaviour
{
    public float speed = 200f;
    private bool spinning = false;

    public void SetSpinning(bool state)
    {
        spinning = state;
    }

    void Update()
    {
        if (spinning)
        {
            transform.Rotate(0f, 0f, speed * Time.deltaTime);
        }
    }
}