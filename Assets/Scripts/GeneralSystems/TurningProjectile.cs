using UnityEngine;

public class TurningProjectile : MonoBehaviour
{
    [SerializeField] private Rigidbody2D projectileRigidbody;
    [SerializeField] private PROJECTILETYPE projectileType;

    private enum PROJECTILETYPE
    {
        ARROW,
        SPIKE,
        ROCK
    }

    // Update is called once per frame
    void Update()
    {
        if (projectileRigidbody != null)
        {
            float fallDirAngle = Vector2.SignedAngle(Vector2.up, projectileRigidbody.linearVelocity);

            if (projectileRigidbody.linearVelocity.magnitude > 0)
            {
                projectileRigidbody.transform.eulerAngles = new Vector3(0, 0, fallDirAngle);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);
        switch (projectileType)
        {
            case PROJECTILETYPE.ARROW:
                if (projectileRigidbody.linearVelocity.magnitude > 1 && collision.gameObject.GetComponent<HealthComponent>() != null)
                {
                    collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
                    Destroy(gameObject);
                }
                break;
            case PROJECTILETYPE.SPIKE:
                if (projectileRigidbody.linearVelocity.magnitude > 1 && collision.gameObject.GetComponent<HealthComponent>() != null)
                {
                    collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
                    Destroy(gameObject);
                }
                else if (!collision.gameObject.CompareTag("SpikeProjectile") && !collision.collider.isTrigger)
                {
                    Destroy(gameObject);
                }
                break;
            case PROJECTILETYPE.ROCK:
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.name);
        switch (projectileType)
        {
            case PROJECTILETYPE.ARROW:
                if (collision.gameObject.GetComponent<HealthComponent>() == null && !collision.isTrigger && collision.GetComponent<Rigidbody2D>() == null)
                {
                    projectileRigidbody.bodyType = RigidbodyType2D.Static;
                    projectileRigidbody.linearVelocity = Vector2.zero;
                }
                break;
            case PROJECTILETYPE.SPIKE:
                if (projectileRigidbody.linearVelocity.magnitude > 1 && collision.gameObject.GetComponent<HealthComponent>() != null)
                {
                    collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
                    Destroy(gameObject);
                }
                else if (!collision.gameObject.CompareTag("SpikeProjectile") && !collision.isTrigger)
                {
                    Destroy(gameObject);
                }
                break;
            case PROJECTILETYPE.ROCK:
                break;
        }
    }
}
