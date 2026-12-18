using UnityEngine;

public class ManEaterHazard : MonoBehaviour
{
    [SerializeField] private FollowPlayerPosition maneaterFlight;
    [SerializeField] private Timer deathTimer;

    private void Update()
    {
        if (deathTimer.isFinished)
        {
            maneaterFlight.enabled = false;
        }
    }
}
