using System.Collections;
using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{
    public float rotateAmount = 90f;
    public float rotateSpeed = 5f;

    private bool isRotating = false;
    private Quaternion targetRotation;

    public void RotatePlatform()
    {
        if (isRotating) return;

        targetRotation = Quaternion.Euler(
            0,
            0,
            transform.eulerAngles.z + rotateAmount
        );

        StartCoroutine(SmoothRotate());
    }

    IEnumerator SmoothRotate()
    {
        isRotating = true;

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * rotateSpeed
            );

            yield return null;
        }

        transform.rotation = targetRotation;
        isRotating = false;
    }
}