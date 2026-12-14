using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    public delegate void LevelComplete();
    public static event LevelComplete OnLevelComplete;

    private GameObject player;

    private void Awake()
    {
        RelicInteraction.OnRelicPickup += ActivateFinishLine;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        gameObject.GetComponent<Collider2D>().enabled = false;
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == player.GetComponent<Collider2D>())
        {
            OnLevelComplete();
        }
    }

    private void ActivateFinishLine()
    {
        gameObject.GetComponent<Collider2D>().enabled = true;
        gameObject.GetComponent<SpriteRenderer>().enabled = true;
    }

    private void OnDestroy()
    {
        RelicInteraction.OnRelicPickup -= ActivateFinishLine;
    }
}
