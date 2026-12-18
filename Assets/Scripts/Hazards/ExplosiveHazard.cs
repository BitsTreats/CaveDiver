using UnityEngine;

public class ExplosiveHazard : MonoBehaviour
{
    [SerializeField] private Collider2D explosion;
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private GameObject model;
    [SerializeField] private Timer explosionLifespanTimer;

    private void Awake()
    {
        trigger.OnHazardTriggered += Explode;
        explosionLifespanTimer.OnTimerTimeOut += DeleteAfterExplosion;
    }

    void Start()
    {
        explosion.gameObject.SetActive(false);
    }

    private void Explode()
    {
        explosion.gameObject.SetActive(true);
        explosionLifespanTimer.StartTimer();
    }

    private void DeleteAfterExplosion()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered += Explode;
        explosionLifespanTimer.OnTimerTimeOut += DeleteAfterExplosion;
    }
}
