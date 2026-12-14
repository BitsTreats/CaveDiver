using UnityEngine;
using UnityEngine.InputSystem;

public class RelicInteraction : MonoBehaviour
{
    [SerializeField] private GameObject _relic;

    private GameObject _player;
    private bool _isPlayerInInteractionZone;

    public delegate void RelicPickup();
    public static event RelicPickup OnRelicPickup;

    private void Start()
    {
        _player = GameObject.FindWithTag("Player");
        PlayerMovement.OnPlayerInteraction += PickUpRelic;
        _isPlayerInInteractionZone = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == _player.GetComponent<Collider2D>())
        {
            _isPlayerInInteractionZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == _player.GetComponent<Collider2D>())
        {
            _isPlayerInInteractionZone = false;
        }
    }

    private void PickUpRelic()
    {
        if (_isPlayerInInteractionZone)
        {
            if (OnRelicPickup != null)
            {
                OnRelicPickup();
                Destroy(_relic);
                PlayerMovement.OnPlayerInteraction -= PickUpRelic;
            }
        }
    }
}
