using UnityEngine;
using UnityEngine.SceneManagement;

public class KillBarrierMover : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private float movementSpeed;

   [HideInInspector] public bool canMove;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        canMove = false;
        RelicInteraction.OnRelicPickup += StartBarrier;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player != null && collision == player.GetComponent<Collider2D>())
        {
            player.GetComponent<HealthComponent>().TakeDamage(999);
        }
    }

    private void StartBarrier()
    {
        canMove = true;
    }

    private void Update()
    {
        if (canMove)
        {
            transform.position += Vector3.right * movementSpeed * Time.deltaTime;
        }
    }
}
