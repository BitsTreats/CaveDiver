using UnityEngine;

public class RopeBreak : MonoBehaviour
{
    HingeJoint2D hingeToBreak;

    private void Start()
    {
        hingeToBreak = gameObject.GetComponent<HingeJoint2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Hazard") && collision.gameObject.GetComponent<Rigidbody2D>() != null
            && collision.gameObject.GetComponent<HingeJoint2D>() == null)
        {
            hingeToBreak.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Hazard") && collision.gameObject.GetComponent<Rigidbody2D>() != null
            && collision.gameObject.GetComponent<HingeJoint2D>() == null)
        {
            hingeToBreak.enabled = false;
        }
    }
}
