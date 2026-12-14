using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    private Rigidbody2D arrowRb;

    private void Start()
    {
        arrowRb = GetComponent<Rigidbody2D>();
        arrowRb.AddForce(new Vector2(-2, 20), ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        float fallDirAngle = Vector2.SignedAngle(Vector2.up, arrowRb.linearVelocity);

        if (arrowRb.linearVelocity.magnitude > 0)
        {
            arrowRb.transform.eulerAngles = new Vector3(0, 0, fallDirAngle);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (arrowRb.linearVelocity.magnitude > 1 && collision.gameObject.GetComponent<HealthComponent>() != null)
        {
            collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        arrowRb.bodyType = RigidbodyType2D.Kinematic;
        arrowRb.linearVelocity = Vector2.zero;
    }
}
