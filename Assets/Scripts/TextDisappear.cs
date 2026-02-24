using UnityEngine;
using TMPro; // Use this if you're using TextMeshPro

public class TextDisappear : MonoBehaviour
{
    public float delay = 5f;

    void Start()
    {
        // This tells Unity to destroy this object after 'delay' seconds
        Destroy(gameObject, delay);
    }
}