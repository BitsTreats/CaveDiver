using UnityEngine;

public class RubbleHazard : MonoBehaviour
{
    [SerializeField] private GameObject rubble;
    [SerializeField] private int rubbleAmount;
    [SerializeField] private GameObject rubbleSpawnLocation;
    [SerializeField] private HazardTrigger trigger;

    private Vector2 spawnLoc;

    private void Awake()
    {
        trigger.OnHazardTriggered += SpawnRubble;
    }

    private void Start()
    {
        spawnLoc = rubbleSpawnLocation.transform.position;
    }

    private void SpawnRubble()
    {
        for (int i = 0; i < rubbleAmount; i++)
        {
            Vector2 randomOffset = new Vector2(Random.Range(0, 3), 0);
            Instantiate(rubble, spawnLoc + randomOffset, Quaternion.identity);
        }
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= SpawnRubble;
    }
}
