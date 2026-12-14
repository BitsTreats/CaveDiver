using UnityEngine;

public class HazardTrigger : MonoBehaviour
{
    public delegate void HazardTriggered();
    public event HazardTriggered OnHazardTriggered;

    private void Awake()
    {
        RelicInteraction.OnRelicPickup += ActivateHazardTrigger;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void ActivateHazardTrigger()
    {
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (OnHazardTriggered != null && collision.GetComponent<Rigidbody2D>() != null)
        {
            OnHazardTriggered();
        }

        gameObject.SetActive(false); 
    }

    private void OnDestroy()
    {
        RelicInteraction.OnRelicPickup -= ActivateHazardTrigger;
    }
}
