using UnityEngine;

public class ActiovationArea : MonoBehaviour
{
    public delegate void AreaEntered();
    public event AreaEntered OnAreaEnter;

    public delegate void AreaExited();
    public event AreaExited OnAreaExit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnAreaEnter.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            OnAreaEnter.Invoke();
        }
    }
}
