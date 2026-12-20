using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Rendering.CameraUI;

public class FollowPlayerNavAgent : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float accelSpeed;
    [SerializeField] private float turnSpeed;

    public bool canFollow = true;

    private Vector3 currentPlayerPos;

    private void UpdatePlayerPos(Vector3 newPlayerPos)
    {
        currentPlayerPos = newPlayerPos;
    }

    private void Awake()
    {
        HiveMind.PlayerPositionChange += UpdatePlayerPos;
    }

    private void Start()
    {
        navAgent.speed = moveSpeed;
        navAgent.angularSpeed = turnSpeed;
        navAgent.acceleration = accelSpeed;
    }

    void MovementSpeedLimiter()
    {
        if (navAgent.velocity.magnitude > moveSpeed)
        {
            navAgent.velocity = Vector3.ClampMagnitude(navAgent.velocity, moveSpeed);
        }
    }

    void FixedUpdate()
    {
        if (canFollow)
        {
            Vector3 moveDir = (currentPlayerPos - navAgent.transform.position).normalized;
            float lookDir = Vector2.SignedAngle(Vector2.up, moveDir);
            float currentLookDir = navAgent.transform.eulerAngles.z;
            float newAngle = Mathf.MoveTowardsAngle(currentLookDir, lookDir, turnSpeed * Time.deltaTime);
            navAgent.transform.rotation = Quaternion.Euler(0, 0, newAngle);
            Vector3 followDir = Quaternion.Euler(0, 0, newAngle) * Vector3.up;
            navAgent.velocity = followDir * moveSpeed;
            MovementSpeedLimiter();
        }
    }

    private void OnDestroy()
    {
        HiveMind.PlayerPositionChange -= UpdatePlayerPos;
    }
}
