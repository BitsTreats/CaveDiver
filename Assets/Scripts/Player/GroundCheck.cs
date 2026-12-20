using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject thrusters;
    [SerializeField] private LayerMask groundMask;

    public bool isGrounded = false;

    private void Update()
    {
        if (Physics2D.CircleCast(transform.position, transform.lossyScale.x, -Vector2.up, 0, groundMask).collider != null)
        {
            isGrounded = true;
            player.GetComponent<PlayerBoost>().ReduceOverheat(100);
            thrusters.transform.rotation = Quaternion.Euler(Vector2.up);
            player.GetComponent<PlayerMovement>().currentMovementState = PlayerMovement.MOVEMENT_STATE.GROUNDED;
        }
        else
        {
            isGrounded = false;
            player.GetComponent<PlayerMovement>().currentMovementState = PlayerMovement.MOVEMENT_STATE.FLYING;
        }
    }
}
