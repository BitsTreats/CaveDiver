using UnityEngine;

public class RockShootingGeyserHazard : MonoBehaviour
{
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private GameObject rock;
    [SerializeField] private float rockSpeed;

    private void Awake()
    {
        trigger.OnHazardTriggered += ShootRock;
    }

    private void Start()
    {
        rock.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    private void ShootRock()
    {
        rock.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        rock.GetComponent<Rigidbody2D>().AddForce(transform.up * rockSpeed * rock.GetComponent<Rigidbody2D>().mass, ForceMode2D.Impulse);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ShootRock;
    }
}
