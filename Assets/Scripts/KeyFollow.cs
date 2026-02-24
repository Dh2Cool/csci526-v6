using UnityEngine;

public class KeyFollow : MonoBehaviour
{
    public Transform player;
    public float hoverHeight = 2f;
    public float floatSpeed = 2f;
    public float floatAmount = 0.2f;

    void Start()
    {
        FindActivePlayer();
    }

    void Update()
    {
        // Always follow the ACTIVE player, not just any player tag
        if (player == null || !IsActivePlayer())
        {
            FindActivePlayer();

            if (player == null)
            {
                Debug.LogWarning("KeyFollow: No active player found!");
                return;
            }
        }

        float yOffset = hoverHeight + Mathf.Sin(Time.time * floatSpeed) * floatAmount;
        transform.position = new Vector3(player.position.x, player.position.y + yOffset, transform.position.z);
    }

    private void FindActivePlayer()
    {
        // Find ALL players, pick the active one
        GameObject[] allPlayers = GameObject.FindGameObjectsWithTag("Player");

        if (allPlayers.Length == 0)
        {
            Debug.LogWarning("KeyFollow: No GameObjects with tag 'Player' found!");
            player = null;
            return;
        }

        foreach (GameObject p in allPlayers)
        {
            PlayerController pc = p.GetComponent<PlayerController>();

            if (pc != null && pc.isActive && pc.isOriginal)
            {
                player = p.transform;
                Debug.Log($"KeyFollow: Now following {p.name}");
                return;
            }
        }

        // Fallback — just follow first one found
        player = allPlayers[0].transform;
        Debug.LogWarning("KeyFollow: No isOriginal active player found, using fallback.");
    }

    private bool IsActivePlayer()
    {
        PlayerController pc = player.GetComponent<PlayerController>();

        if (pc == null)
            return false;

        if (!pc.isActive)
            return false;

        if (!pc.isOriginal)
            return false;

        return true;
    }
}