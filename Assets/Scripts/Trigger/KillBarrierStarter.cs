using UnityEngine;

public class KillBarrierStarter : MonoBehaviour
{
    [SerializeField] private GameObject killBarrier;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        killBarrier.GetComponent<KillBarrierMover>().canMove = true;
    }
}
