using System.Collections.Generic;
using UnityEngine;

public class ChainVisuals : MonoBehaviour
{
    [Header("References")]
    public Transform anchor;
    public Transform ball;
    public GameObject chainLinkPrefab;

    [Header("Chain Settings")]
    public float linkSpacing = 0.35f;
    public bool buildOnStart = true;

    private readonly List<GameObject> links = new List<GameObject>();

    private void Start()
    {
        if (buildOnStart)
        {
            BuildChain();
        }
    }

    private void LateUpdate()
    {
        UpdateChain();
    }

    [ContextMenu("Build Chain")]
    public void BuildChain()
    {
        ClearChain();

        if (anchor == null || ball == null || chainLinkPrefab == null)
            return;

        float distance = Vector2.Distance(anchor.position, ball.position);
        int linkCount = Mathf.Max(2, Mathf.FloorToInt(distance / linkSpacing));

        for (int i = 1; i < linkCount; i++)
        {
            float t = i / (float)linkCount;
            Vector3 pos = Vector3.Lerp(anchor.position, ball.position, t);

            GameObject link = Instantiate(chainLinkPrefab, pos, Quaternion.identity, transform);
            links.Add(link);
        }

        UpdateChain();
    }

    private void UpdateChain()
    {
        if (anchor == null || ball == null) return;
        if (links.Count == 0) return;

        Vector3 start = anchor.position;
        Vector3 end = ball.position;
        Vector3 dir = end - start;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle + 90f);

        for (int i = 0; i < links.Count; i++)
        {
            float t = (i + 1f) / (links.Count + 1f);
            Vector3 pos = Vector3.Lerp(start, end, t);

            if (links[i] != null)
            {
                links[i].transform.position = pos;
                links[i].transform.rotation = rot;
            }
        }
    }

    [ContextMenu("Clear Chain")]
    public void ClearChain()
    {
        foreach (GameObject link in links)
        {
            if (link != null)
            {
                Destroy(link);
            }
        }

        links.Clear();
    }
}