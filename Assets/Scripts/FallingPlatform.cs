using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeDuration = 0.4f;
    public float shakeMagnitude = 0.05f;

    [Header("Respawn Settings")]
    public float respawnTime = 15f;

    private Vector3 originalPos;
    private bool hasTriggered = false;

    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        originalPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasTriggered && collision.gameObject.CompareTag("Player"))
        {
            hasTriggered = true;
            StartCoroutine(ShakeAndRespawn());
        }
    }

    IEnumerator ShakeAndRespawn()
    {
        float elapsed = 0f;

        // SHAKE
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            transform.position = originalPos + new Vector3(x, 0, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;

        // DESPAWN
        sr.enabled = false;
        col.enabled = false;

        // WAIT
        yield return new WaitForSeconds(respawnTime);

        // RESPAWN
        sr.enabled = true;
        col.enabled = true;
        hasTriggered = false;
    }
}