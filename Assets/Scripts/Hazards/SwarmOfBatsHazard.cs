using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;

public class SwarmOfBatsHazard : MonoBehaviour
{
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private GameObject[] patrolPositions;
    [SerializeField] protected float swarmSpeed;

    private NavMeshAgent swarmAgent;

    private int nextPatrolPosNum = 0;

    private void Awake()
    {
        trigger.OnHazardTriggered += ActivateBats;
        swarmAgent = GetComponent<NavMeshAgent>();
        swarmAgent.speed = swarmSpeed;
    }

    private void ActivateBats()
    {
        gameObject.SetActive(true);
    }

    void Start()
    {
        gameObject.SetActive(false);    
    }

    private void BatPatrol(GameObject[] patrolPositions)
    {
        if (swarmAgent.remainingDistance < 1 && nextPatrolPosNum < patrolPositions.Length - 1)
        {
            swarmAgent.SetDestination(patrolPositions[nextPatrolPosNum].transform.position);
            nextPatrolPosNum++;
        }
        else if (swarmAgent.remainingDistance < 1 && nextPatrolPosNum == patrolPositions.Length - 1)
        {
            swarmAgent.SetDestination(patrolPositions[nextPatrolPosNum].transform.position);
            nextPatrolPosNum = 0;
        }
    }

    void Update()
    {
        Debug.Log(swarmAgent.isOnNavMesh);
        BatPatrol(patrolPositions);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ActivateBats;
    }
}
