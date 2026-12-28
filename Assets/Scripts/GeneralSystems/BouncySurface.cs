using UnityEngine;

public class BouncySurface : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject.name);

        if (collision.gameObject.GetComponent<Rigidbody2D>() != null && collision.gameObject.GetComponent<HingeJoint2D>() == null)
        {
            Vector2 bounceDir = (collision.transform.position - transform.position).normalized;
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(bounceDir * (collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude / 2), ForceMode2D.Impulse);
        }
    }
}
