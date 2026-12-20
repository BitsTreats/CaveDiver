using UnityEngine;

public class FollowPlayerPosition : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidbodyToMove;
    [SerializeField] private float moveForce;
    [SerializeField] bool isSpeedLimited;

    private Vector3 playerPosition;

    private void Awake()
    {
        HiveMind.PlayerPositionChange += CurrentPlayerPos;
    }

    private void CurrentPlayerPos(Vector3 newPlayerPos)
    {
        playerPosition = newPlayerPos;
    }

    void MovementSpeedLimiter()
    {
        if (rigidbodyToMove.linearVelocity.magnitude > moveForce)
        {
            rigidbodyToMove.linearVelocity = Vector2.ClampMagnitude(rigidbodyToMove.linearVelocity, moveForce);
        }
    }

    private void FixedUpdate()
    {
        var moveDir = (playerPosition - transform.position).normalized;
        rigidbodyToMove.AddForce(moveDir * moveForce, ForceMode2D.Force);
        if (isSpeedLimited)
        {
            MovementSpeedLimiter();
        }
    }

    private void OnDestroy()
    {
        HiveMind.PlayerPositionChange += CurrentPlayerPos;
    }
}
