using System;
using System.Linq;
using UnityEngine;

public class SpikeProjectile : MonoBehaviour
{
    private Rigidbody2D spikeRb;

    private void Start()
    {
        spikeRb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float fallDirAngle = Vector2.SignedAngle(Vector2.up, spikeRb.linearVelocity);

        if (spikeRb.linearVelocity.magnitude > 0)
        {
            spikeRb.transform.eulerAngles = new Vector3(0, 0, fallDirAngle);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (spikeRb.linearVelocity.magnitude > 1 && collision.gameObject.GetComponent<HealthComponent>() != null)
        {
            collision.gameObject.GetComponent<HealthComponent>().TakeDamage(10);
            Destroy(this.gameObject);
        }
        else if (!collision.gameObject.CompareTag("SpikeProjectile") && !collision.isTrigger)
        {
            Destroy(this.gameObject);
        }
    }
}
