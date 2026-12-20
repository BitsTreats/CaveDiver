using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] GameObject parentObject;
    [SerializeField] GameObject explosionArea;
    [SerializeField] float explosionPower;
    [SerializeField] HazardTrigger explosionTrigger;
    [SerializeField] Timer explosionLifeTimer;

    private void Awake()
    {
        explosionTrigger.OnHazardTriggered += Explode;
        explosionLifeTimer.OnTimerTimeOut += CleanUp;
    }

    private void Start()
    {
        explosionArea.SetActive(false);
    }

    private void Explode()
    {
        explosionArea.SetActive(true);
        explosionLifeTimer.StartTimer();
    }

    private void CleanUp()
    {
        Destroy(parentObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            Vector2 explosionPushDir = (collision.transform.position - transform.position).normalized;
            collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = explosionPushDir * explosionPower;
        }
    }

    private void OnDestroy()
    {
        explosionTrigger.OnHazardTriggered -= Explode;
        explosionLifeTimer.OnTimerTimeOut -= CleanUp;
    }
}
