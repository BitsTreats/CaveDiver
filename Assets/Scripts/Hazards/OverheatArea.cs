using UnityEngine;

public class OverheatArea : MonoBehaviour
{
    [SerializeField] private int overheatMultIncrease;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBoost>() != null)
        {
            collision.GetComponent<PlayerBoost>().overheatMult += overheatMultIncrease;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBoost>() != null)
        {
            collision.GetComponent<PlayerBoost>().overheatMult -= overheatMultIncrease;
        }
    }
}
