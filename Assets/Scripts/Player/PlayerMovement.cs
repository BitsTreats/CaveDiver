using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static PlayerMovement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionAsset playerActions;
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] GroundCheck groundCheck;
    private InputActionMap playerGroundedActions;

    [SerializeField] private float movementSpeed;
    [SerializeField] private float maxMovementSpeed = 12f;
    [SerializeField] private float jumpForce;

    public delegate void PlayerInteraction();
    public static event PlayerInteraction OnPlayerInteraction;

    public MOVEMENT_STATE currentMovementState = MOVEMENT_STATE.GROUNDED;

    private HealthComponent healthComponent;

    public enum MOVEMENT_STATE
    {
        GROUNDED,
        FLYING
    }
    
    void Start()
    {
        playerGroundedActions = playerActions.FindActionMap("Grounded");
        playerActions.FindAction("PickUp").performed += context => Interaction();
        healthComponent = gameObject.GetComponent<HealthComponent>();
    }

    void MovementSpeedLimiter()
    {
        if (playerRb.linearVelocity.magnitude > maxMovementSpeed)
        {
            playerRb.linearVelocity = Vector2.ClampMagnitude(playerRb.linearVelocity, maxMovementSpeed);
        }
    }

    void HandleMovement()
    {
        if (currentMovementState == MOVEMENT_STATE.GROUNDED && healthComponent.isAlive)
        {
            playerGroundedActions.Enable();

            if (playerGroundedActions.FindAction("MLeft").IsPressed())
            {
                playerRb.AddForce(Vector2.left * movementSpeed * Time.deltaTime);
            }
            else if(playerGroundedActions.FindAction("MRight").IsPressed())
            {
                playerRb.AddForce(Vector2.right * movementSpeed * Time.deltaTime);
            }

            if (playerGroundedActions.FindAction("Jump").WasPressedThisFrame())
            {
                playerRb.linearVelocityY = 0f;
                playerRb.AddRelativeForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }

            MovementSpeedLimiter();
        }
    }
    
    void Interaction()
    {
        if (OnPlayerInteraction != null && healthComponent.isAlive)
        {
            OnPlayerInteraction();
        }
    }

    void Update()
    {
        HandleMovement();
    }
}
