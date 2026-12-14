using System;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    [SerializeField] public GameObject targetPosition;
    [SerializeField] private GameObject player;
    [SerializeField] private float lerpStrength;
    [SerializeField] private float camDistance;
    [SerializeField] private float lookAheadAmount;

    private float lookAheadPosSpeedMin = 8f;
    private float lookAheadNegSpeedMin = -8f;

    private Vector3 camOffset;

    private void Start()
    {
        camOffset = new Vector3(0, 0, -camDistance);
    }

    void FollowTarget()
    {
        Vector3 playerSpeedOffset = new Vector3(player.GetComponent<Rigidbody2D>().linearVelocityX, 0, 0).normalized * lookAheadAmount;

        if (targetPosition != null && player.GetComponent<Rigidbody2D>().linearVelocityX < lookAheadNegSpeedMin || player.GetComponent<Rigidbody2D>().linearVelocityX > lookAheadPosSpeedMin)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition.transform.position + playerSpeedOffset + camOffset, lerpStrength);
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition.transform.position + camOffset, lerpStrength);
        }
    }

    void FixedUpdate()
    {
        FollowTarget();
    }
}
