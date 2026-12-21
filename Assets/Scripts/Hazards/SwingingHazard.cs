using UnityEngine;

public class SwingingHazard : MonoBehaviour
{
    [SerializeField] HazardTrigger trigger;
    [SerializeField] GameObject swingingBody;
    [SerializeField] float swingSpeed;

    private void OnEnable()
    {
        trigger.OnHazardTriggered += Swing;
    }

    private void Start()
    {
        swingingBody.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
    }

    private void Swing()
    {
        swingingBody.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        swingingBody.GetComponent<Rigidbody2D>().AddForceX(swingSpeed * swingingBody.GetComponent<Rigidbody2D>().mass, ForceMode2D.Impulse);
        Debug.Log(swingingBody.GetComponent<Rigidbody2D>().linearVelocity);
    }

    private void OnDisable()
    {
        trigger.OnHazardTriggered -= Swing;
    }
}
