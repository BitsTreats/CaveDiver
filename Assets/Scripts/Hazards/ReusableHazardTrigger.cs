using UnityEngine;
using static HazardTrigger;

public class ReusableHazardTrigger : MonoBehaviour
{
    public delegate void ReusableTrigger();
    public event ReusableTrigger OnTriggerTriggered;

    [SerializeField] Timer cooldownTimer;

    private void OnEnable()
    {
        cooldownTimer.OnTimerTimeOut += RearmTrigger;
    }

    void RearmTrigger()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (OnTriggerTriggered != null && collision.GetComponent<Rigidbody2D>() != null)
        {
            OnTriggerTriggered.Invoke();
        }

        cooldownTimer.StartTimer();
        gameObject.GetComponent<BoxCollider2D>().enabled = false;
    }

    private void OnDisable()
    {
        cooldownTimer.OnTimerTimeOut -= RearmTrigger;
    }
}
