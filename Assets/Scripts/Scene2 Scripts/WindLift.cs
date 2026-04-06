using UnityEngine;

public class WindLift : MonoBehaviour
{
    public float liftForce = 6f;
    public ParticleSystem airParticles;

    [SerializeField] private bool startActive = true;
    private bool windActive = false;

    private void Start()
    {
        SetWind(startActive);
    }

    public void SetWind(bool state)
    {
        windActive = state;

        if (airParticles != null)
        {
            if (windActive)
                airParticles.Play();
            else
                airParticles.Stop();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!windActive) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            rb.AddForce(Vector2.up * liftForce);
        }
    }
}