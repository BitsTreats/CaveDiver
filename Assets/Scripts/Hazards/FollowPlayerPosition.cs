using UnityEngine;

public class FollowPlayerPosition : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidbodyToMove;
    private GameObject player;
    [SerializeField] private float lookForce;
    [SerializeField] private Timer deathTimer;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (!deathTimer.isFinished)
        {
            rigidbodyToMove.AddForce((player.transform.position - transform.position) * lookForce * Time.deltaTime, ForceMode2D.Impulse);
        }
        else
        {
            return;
        }
    }
}
