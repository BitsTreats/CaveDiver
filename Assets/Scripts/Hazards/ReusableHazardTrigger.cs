using UnityEngine;
using static HazardTrigger;

public class ReusableHazardTrigger : MonoBehaviour
{
    public delegate void ReusableTrigger();
    public event ReusableTrigger OnTriggerTriggered;

    [SerializeField] Timer cooldownTimer;

    private void Awake()
    {
        cooldownTimer.OnTimerTimeOut += RearmTrigger;
    }

    void RearmTrigger()
    {
        gameObject.GetComponent<Collider2D>().enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (OnTriggerTriggered != null && collision.GetComponent<Rigidbody2D>() != null)
        {
            OnTriggerTriggered.Invoke();
        }

        cooldownTimer.StartTimer();
        gameObject.GetComponent<Collider2D>().enabled = false;
    }

    private void OnDestroy()
    {
        cooldownTimer.OnTimerTimeOut -= RearmTrigger;
    }
}
