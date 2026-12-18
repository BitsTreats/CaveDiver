using UnityEngine;

public class JumpingHazard : MonoBehaviour
{
    [SerializeField] private Rigidbody2D launchRb;
    [SerializeField] private float launchStrength;
    [SerializeField] protected HazardTrigger trigger;

    private void Awake()
    {
        trigger.OnHazardTriggered += LaunchRigidbody;
    }

    private void LaunchRigidbody()
    {
        launchRb.bodyType = RigidbodyType2D.Dynamic;
        launchRb.AddForceY(launchStrength, ForceMode2D.Impulse);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= LaunchRigidbody;
    }
}
