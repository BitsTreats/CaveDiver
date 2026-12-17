using UnityEngine;

public class PushOrPullArea : MonoBehaviour
{
    private enum AREA_TYPE
    {
        PUSH_FROM_CENTER,
        PULL_TO_CENTER,
        PUSH_UP,
        PULL_DOWN
    }

    [SerializeField] private AREA_TYPE type;
    [SerializeField] private float areaStrengthAgainstPlayer;
    [SerializeField] private float areaStrengthAgainstEnviroment;

    private Vector2 pushDir = Vector2.zero;

    private void Push(Collider2D collision, Vector2 pushDir)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Rigidbody2D>().AddForce(pushDir * areaStrengthAgainstPlayer * collision.GetComponent<Rigidbody2D>().mass * Time.deltaTime, ForceMode2D.Impulse);
        }
        else
        {
            collision.GetComponent<Rigidbody2D>().AddForce(pushDir * areaStrengthAgainstEnviroment * collision.GetComponent<Rigidbody2D>().mass * Time.deltaTime, ForceMode2D.Impulse);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.GetComponent<Rigidbody2D>() == null)
        {
            return;
        }

        switch (type)
        {
            case AREA_TYPE.PUSH_FROM_CENTER:
                pushDir = collision.transform.position - transform.position;
                break;
            case AREA_TYPE.PULL_TO_CENTER:
                pushDir = transform.position - collision.transform.position;
                break;
            case AREA_TYPE.PUSH_UP:
                pushDir = Vector2.up;
                break;
            case AREA_TYPE.PULL_DOWN:
                pushDir = Vector2.down;
                break;
            default:
                break;
        }

        Push(collision, pushDir);
    }
}
