using System.Collections.Generic;
using UnityEngine;

public class GeneralObjectPool : MonoBehaviour
{
    [SerializeField] public GameObject objectToPool;
    [SerializeField] public int poolAmount;

    private Queue<GameObject> objectPool = new Queue<GameObject>();

    public void CreatePooledObjects()
    {
        for (int i = 1; i <= poolAmount; i++)
        {
            var newSpike = Instantiate(objectToPool);
            newSpike.SetActive(false);
            objectPool.Enqueue(newSpike);
        }
    }

    public GameObject GetObjectFromPool()
    {
        if (objectPool.Count > 0)
        {
            var spike = objectPool.Dequeue();
            spike.SetActive(true);
            return spike;
        }
        else
        {
            return Instantiate(objectToPool);
        }
    }
}
