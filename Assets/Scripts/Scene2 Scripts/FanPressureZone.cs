using System.Collections.Generic;
using UnityEngine;

public class FanWindPressureZone : MonoBehaviour
{
    [Range(0f, 1f)]
    public float slowedMultiplier = 0.15f;

    public bool active = true;

    private readonly Dictionary<PlayerController, float> originalMultipliers = new Dictionary<PlayerController, float>();

    public void SetActiveState(bool state)
    {
        active = state;

        if (!active)
            RestoreAll();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!active) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        if (originalMultipliers.ContainsKey(player)) return;

        originalMultipliers[player] = player.speedMultiplier;
        player.speedMultiplier = Mathf.Min(player.speedMultiplier, slowedMultiplier);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        Restore(player);
    }

    private void Restore(PlayerController player)
    {
        if (!originalMultipliers.TryGetValue(player, out float original)) return;

        if (player != null)
            player.speedMultiplier = original;

        originalMultipliers.Remove(player);
    }

    private void RestoreAll()
    {
        foreach (var pair in originalMultipliers)
        {
            if (pair.Key != null)
                pair.Key.speedMultiplier = pair.Value;
        }

        originalMultipliers.Clear();
    }
}