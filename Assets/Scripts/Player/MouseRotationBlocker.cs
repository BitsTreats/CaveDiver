using UnityEngine;

public class MouseRotationBlocker : MonoBehaviour
{
    private GameObject player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        player.GetComponent<PlayerBoost>().allowedToRotate = false;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        player.GetComponent<PlayerBoost>().allowedToRotate = true;
    }
}
