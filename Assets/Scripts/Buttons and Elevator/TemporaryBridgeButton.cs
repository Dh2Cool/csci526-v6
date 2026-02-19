using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StepBridgeButton : MonoBehaviour
{
    [System.Serializable]
    public class TimedBridge
    {
        public GameObject bridgeObject;
        public float disappearTime;
    }

    public List<TimedBridge> bridges = new List<TimedBridge>();

    private bool isRunning = false;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;

        foreach (var b in bridges)
        {
            if (b.bridgeObject != null)
                b.bridgeObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            if (!isRunning)
                StartCoroutine(ActivateBridges());
        }
    }

    IEnumerator ActivateBridges()
    {
        isRunning = true;

        transform.localScale = new Vector3(originalScale.x, originalScale.y * 0.6f, originalScale.z);

        // Turn all on immediately
        foreach (var b in bridges)
        {
            if (b.bridgeObject != null)
                b.bridgeObject.SetActive(true);
        }

        // Handle each disappearance separately
        foreach (var b in bridges)
        {
            StartCoroutine(DisableAfterTime(b.bridgeObject, b.disappearTime));
        }

        yield return new WaitForSeconds(bridges[bridges.Count - 1].disappearTime);

        transform.localScale = originalScale;
        isRunning = false;
    }

    IEnumerator DisableAfterTime(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);

        if (obj != null)
            obj.SetActive(false);
    }
}
