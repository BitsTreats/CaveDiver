using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.Rendering.CameraUI;

public class FollowPlayerNavAgent : MonoBehaviour
{
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private float moveSpeed;

    private bool canFollow = true;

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
    }

    void Update()
    {
        if (canFollow)
        {
            navAgent.velocity = (currentPlayerPos - navAgent.transform.position) * 2 * moveSpeed * Time.deltaTime;
            float lookAngle = Vector2.SignedAngle(Vector2.up, currentPlayerPos - navAgent.transform.position);
            navAgent.transform.eulerAngles = new Vector3(0, 0, lookAngle);
        }
    }

    private void OnDestroy()
    {
        HiveMind.PlayerPositionChange -= UpdatePlayerPos;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<HealthComponent>() == null && !collision.isTrigger && collision.GetComponent<Rigidbody2D>() == null)
        {
            canFollow = false;
            navAgent.velocity = Vector3.zero;
        }
    }
}
