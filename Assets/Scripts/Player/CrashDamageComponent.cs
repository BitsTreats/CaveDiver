using UnityEngine;

public class CrashDamageComponent : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private PlayerMovement playerMovement;

    private float speedBefCol;

    private Rigidbody2D playerRb;
    private HealthComponent healthComponent;
    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        healthComponent = GetComponent<HealthComponent>();
    }

    private void FixedUpdate()
    {
        speedBefCol = playerRb.linearVelocity.magnitude;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GetComponent<Collider2D>().IsTouchingLayers(groundLayer) && playerMovement.currentMovementState == PlayerMovement.MOVEMENT_STATE.FLYING)
        {
            healthComponent.TakeDamage(speedBefCol);
        }
    }
}
