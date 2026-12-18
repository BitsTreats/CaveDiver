using UnityEngine;

public class FollowPlayerPosition : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidbodyToMove;
    [SerializeField] private float moveForce;

    private Vector3 playerPosition;

    private void Awake()
    {
        HiveMind.PlayerPositionChange += CurrentPlayerPos;
    }

    private void CurrentPlayerPos(Vector3 newPlayerPos)
    {
        playerPosition = newPlayerPos;
    }

    private void Update()
    {
        rigidbodyToMove.AddForce((playerPosition - transform.position) * moveForce * Time.deltaTime, ForceMode2D.Impulse);
    }

    private void OnDestroy()
    {
        HiveMind.PlayerPositionChange += CurrentPlayerPos;
    }
}
