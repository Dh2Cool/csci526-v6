using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleSwing : MonoBehaviour
{
    public LineRenderer line;
    public float swingDistance = 5f;

    private DistanceJoint2D joint;
    private Rigidbody2D rb;
    private Transform currentHook;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.enabled = false;
        line.positionCount = 0;
    }

    //public void OnSwing(InputAction.CallbackContext context)
    //{
    //    if (!context.performed) return;

    //    if (!joint.enabled)
    //        TryAttach();
    //    else
    //        Detach();
    //}
    public void OnSwing(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        PlayerController player = GetComponent<PlayerController>();
        if (player != null && !player.isActive) return;

        if (!joint.enabled)
            TryAttach();
        else
            Detach();
    }


    void TryAttach()
    {
        Collider2D[] hooks = Physics2D.OverlapCircleAll(transform.position, swingDistance);

        foreach (Collider2D hook in hooks)
        {
            if (hook.GetComponent<SwingPoint>() != null)
            {
                currentHook = hook.transform;

                joint.connectedAnchor = currentHook.position;
                joint.autoConfigureDistance = false;
                joint.distance = Vector2.Distance(transform.position, currentHook.position);
                joint.enabled = true;

                line.positionCount = 2;

                if (AnalyticsManager.Instance != null)
                {
                    AnalyticsManager.Instance.RegisterSwing();
                }
                
                return;
            }
        }
    }

    void Detach()
    {
        joint.enabled = false;
        line.positionCount = 0;
    }

    //yo its me dhruv
    public void ForceDetach()
    {
        joint.enabled = false;
        line.positionCount = 0;
        currentHook = null;
    }


    void Update()
    {
        if (joint.enabled && currentHook != null)
        {
            line.SetPosition(0, transform.position);
            line.SetPosition(1, currentHook.position);
        }
    }
}
