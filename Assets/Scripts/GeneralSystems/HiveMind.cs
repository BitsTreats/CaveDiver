using UnityEngine;
using UnityEngine.Events;

public class HiveMind : MonoBehaviour
{
    private static GameObject player;

    public delegate void PlayerPosition(Vector3 playerPosition);
    public static event PlayerPosition PlayerPositionChange;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        if (PlayerPositionChange != null)
        {
            PlayerPositionChange.Invoke(player.transform.position);
        }
    }
}
