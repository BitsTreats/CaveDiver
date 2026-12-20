using UnityEngine;

public class AlienHiveHazard : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    [SerializeField] private HazardTrigger trigger;

    private GeneralObjectPool beePool;

    void Start()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        beePool = GetComponent<GeneralObjectPool>();
    }

    private void Awake()
    {
        trigger.OnHazardTriggered += HiveFall;
    }

    private void HiveFall()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        for (int i = 1; i <= beePool.poolAmount; i++)
        {
            var newBee = beePool.GetObjectFromPool();
            Vector3 randomOffsetPos = new Vector3(transform.position.x + Random.Range(-0.5f, 2), transform.position.y + Random.Range(-0.5f, 0.5f), 0);
            newBee.transform.position = randomOffsetPos;
        }

        Destroy(parent);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= HiveFall;
    }
}
