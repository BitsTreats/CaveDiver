using UnityEngine;

public class SlowingArea : MonoBehaviour
{
    [SerializeField] private float slowingAmount;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<Rigidbody2D>() == null)
        {
            return;
        }

        if (collision.GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0)
        {
            collision.GetComponent<Rigidbody2D>().linearVelocity = Vector2.Lerp(collision.GetComponent<Rigidbody2D>().linearVelocity, Vector2.zero, slowingAmount * Time.deltaTime);
        }
    }
}
