using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SpikyMushroomHazard : MonoBehaviour
{
    [SerializeField] private Transform projectileSpawnLoc;
    [SerializeField] private GeneralObjectPool spikePool;
    [SerializeField] private HazardTrigger trigger;

    [SerializeField] private float spikeSpeed = 20;

    private void Awake()
    {
        trigger.OnHazardTriggered += ShootSpikes;
    }

    private void Start()
    {
        spikePool.CreatePooledObjects();
    }

    private void ShootSpikes()
    {
        for (int i = 1; i <= spikePool.poolAmount; i++)
        {
            GameObject newSpike = spikePool.GetObjectFromPool();
            newSpike.transform.position = projectileSpawnLoc.position;
            newSpike.GetComponent<Rigidbody2D>().AddForce((transform.up * spikeSpeed) + (transform.right * Random.Range(-spikeSpeed, spikeSpeed)), ForceMode2D.Impulse);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ShootSpikes;
    }
}
