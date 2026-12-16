using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SpikyMushroomHazard : MonoBehaviour
{
    [SerializeField] private Transform projectileSpawnLoc;
    [SerializeField] private GameObject spikeProjectile;
    [SerializeField] private HazardTrigger trigger;

    [SerializeField] private float spikeSpeed = 20;
    [SerializeField] private int spikeAmount = 6;

    private Queue<GameObject> spikePool = new Queue<GameObject>();

    private void CreatePooledSpikes()
    {
        for (int i = 1; i <= spikeAmount; i++)
        {
            var newSpike = Instantiate(spikeProjectile, projectileSpawnLoc.position, Quaternion.identity);
            newSpike.SetActive(false);
            spikePool.Enqueue(newSpike);
        }
    }

    private GameObject GetSpike()
    {
        if (spikePool.Count > 0)
        {
            var spike = spikePool.Dequeue();
            spike.SetActive(true);
            return spike;
        }
        else
        {
            return Instantiate(spikeProjectile);
        }
    }

    private void Awake()
    {
        trigger.OnHazardTriggered += ShootSpikes;
    }

    private void Start()
    {
        CreatePooledSpikes();
    }

    private void ShootSpikes()
    {
        for (int i = 1; i <= spikeAmount; i++)
        {
            GameObject newSpike = GetSpike();
            newSpike.GetComponent<Rigidbody2D>().AddForce((this.transform.up * spikeSpeed) + (this.transform.right * Random.Range(-spikeSpeed, spikeSpeed)), ForceMode2D.Impulse);
        }

        Destroy(this.gameObject);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ShootSpikes;
    }
}
