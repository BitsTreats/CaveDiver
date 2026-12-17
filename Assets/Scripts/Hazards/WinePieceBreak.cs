using UnityEngine;

public class WinePieceBreak : MonoBehaviour
{
    [SerializeField] private Timer deathTimer;
    [SerializeField] private GameObject headWings;

    private void Start()
    {
        headWings.SetActive(false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !deathTimer.isStarted && !deathTimer.isFinished)
        {
            deathTimer.StartTimer();
            headWings.SetActive(true);
            gameObject.GetComponent<HingeJoint2D>().enabled = false;
        }
    }
}
