using System.Collections.Generic;
using UnityEngine;

public class GeneralObjectPool : MonoBehaviour
{
    [SerializeField] public GameObject objectToPool;
    [SerializeField] public int poolAmount;

    public Queue<GameObject> objectPool = new Queue<GameObject>();

    public void CreatePooledObjects()
    {
        for (int i = 1; i <= poolAmount; i++)
        {
            var newObject = Instantiate(objectToPool);
            newObject.SetActive(false);
            if (newObject.GetComponent<TurningProjectile>() != null)
            {
                newObject.GetComponent<TurningProjectile>().parentPool = this;
            }
            objectPool.Enqueue(newObject);
        }
    }

    public GameObject GetObjectFromPool()
    {
        if (objectPool.Count > 0)
        {
            var newObject = objectPool.Dequeue();
            newObject.SetActive(true);
            return newObject;
        }
        else
        {
            var newObject = Instantiate(objectToPool);
            newObject.SetActive(false);
            if (newObject.GetComponent<TurningProjectile>() != null)
            {
                newObject.GetComponent<TurningProjectile>().parentPool = this;
            }

            return Instantiate(newObject);
        }
    }

    public void ReturnObject(GameObject pooledObject)
    {
        pooledObject.SetActive(false);
        objectPool.Enqueue(pooledObject);
    }

    private void OnDisable()
    {
        foreach (var pooledObject in objectPool)
        {
            Destroy(pooledObject);
        }
    }
}
