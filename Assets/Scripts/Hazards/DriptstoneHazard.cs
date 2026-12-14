using UnityEngine;

public class DriptstoneHazard : MonoBehaviour
{
    [SerializeField] private Rigidbody2D dripstone;
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private float dripstoneFallSpeed;

    private bool canBreak;
 
    private void Awake()
    {
        trigger.OnHazardTriggered += Fall;
    }

    private void Fall()
    {
        dripstone.bodyType = RigidbodyType2D.Dynamic;
        dripstone.gravityScale = dripstoneFallSpeed;
        canBreak = true;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (canBreak)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= Fall;
        canBreak = false;
    }
}
