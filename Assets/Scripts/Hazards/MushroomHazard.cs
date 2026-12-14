using UnityEngine;

public class MushroomHazard : MonoBehaviour
{
    [SerializeField] private Collider2D poisonCloud;
    [SerializeField] private HazardTrigger trigger;
    
    private void Awake()
    {
        trigger.OnHazardTriggered += ActivatePoisonCloud;
    }

    private void ActivatePoisonCloud()
    {
        poisonCloud.gameObject.SetActive(true);
    }

    void Start()
    {
        poisonCloud.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ActivatePoisonCloud;
    }
}
