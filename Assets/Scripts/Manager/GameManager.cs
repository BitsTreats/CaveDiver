using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool isLevelFinished;
    public static bool isPlayerAlive;

    private GameObject player;

    private void Awake()
    {
        LevelFinish.OnLevelComplete += LevelComplete;
    }

    private void Start()
    {
        isLevelFinished = false;
        player = GameObject.FindGameObjectWithTag("Player");
        isPlayerAlive = player.GetComponent<HealthComponent>().isAlive;
    }

    private void LevelComplete()
    {
        isLevelFinished = true;
    }

    private void OnDestroy()
    {
        LevelFinish.OnLevelComplete -= LevelComplete;
    }
}
