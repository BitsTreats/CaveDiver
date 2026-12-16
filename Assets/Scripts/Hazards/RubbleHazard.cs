using System.Collections.Generic;
using UnityEngine;

public class RubbleHazard : MonoBehaviour
{
    [SerializeField] private GameObject rubble;
    [SerializeField] private int rubbleAmount;
    [SerializeField] private GameObject rubbleSpawnLocation;
    [SerializeField] private HazardTrigger trigger;

    private Vector2 spawnLoc;

    private Queue<GameObject> rubblePool = new Queue<GameObject>();

    private void CreatePooledRubble()
    {
        for (int i = 1; i <= rubbleAmount; i++)
        {
            var newRubble = Instantiate(rubble, spawnLoc, Quaternion.identity);
            newRubble.SetActive(false);
            rubblePool.Enqueue(newRubble);
        }
    }

    private GameObject GetRubble()
    {
        if (rubblePool.Count > 0)
        {
            var rubble = rubblePool.Dequeue();
            rubble.SetActive(true);
            return rubble;
        }
        else
        {
            return Instantiate(rubble);
        }
    }

    private void Awake()
    {
        trigger.OnHazardTriggered += SpawnRubble;
    }

    private void Start()
    {
        spawnLoc = rubbleSpawnLocation.transform.position;

        CreatePooledRubble();
    }

    private void SpawnRubble()
    {
        for (int i = 0; i < rubbleAmount; i++)
        {
            Vector2 randomOffset = new Vector2(Random.Range(0, 3), 0);
            var newRubble = GetRubble();
            newRubble.transform.position = spawnLoc + randomOffset;
        }
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= SpawnRubble;
    }
}
