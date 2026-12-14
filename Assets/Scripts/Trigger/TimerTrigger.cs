using UnityEngine;

public class TimerTrigger : MonoBehaviour
{
    public delegate void TimerTriggered();
    public event TimerTriggered OnTimerTriggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (OnTimerTriggered != null && collision == GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>())
        {
            OnTimerTriggered();
            gameObject.SetActive(false);
        }
    }
}
