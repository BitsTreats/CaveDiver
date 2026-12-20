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

    private float movementDir;

    public delegate void PlayerInteraction();
    public static event PlayerInteraction OnPlayerInteraction;

    public MOVEMENT_STATE currentMovementState = MOVEMENT_STATE.GROUNDED;

    private HealthComponent healthComponent;

    public enum MOVEMENT_STATE
    {
        GROUNDED,
        FLYING
    }

    private void OnEnable()
    {
        playerActions.FindAction("Movement").performed += HandleMovement;
        playerActions.FindAction("Jump").started += HandleJump;
        playerActions.FindAction("PickUp").performed += Interaction;
    }

    void Start()
    {
        playerGroundedActions = playerActions.FindActionMap("Grounded");
        healthComponent = gameObject.GetComponent<HealthComponent>();
        playerRb = GetComponent<Rigidbody2D>();
        playerGroundedActions.Enable();
    }

    void MovementSpeedLimiter()
    {
        if (playerRb.linearVelocity.magnitude > maxMovementSpeed)
        {
            playerRb.linearVelocity = Vector2.ClampMagnitude(playerRb.linearVelocity, maxMovementSpeed);
        }
    }

    void HandleMovement(InputAction.CallbackContext context)
    {
        Vector2 dir = context.ReadValue<Vector2>();
        movementDir = dir.x;
    }

    void HandleJump(InputAction.CallbackContext context)
    {
        if (currentMovementState == MOVEMENT_STATE.GROUNDED && playerRb != null)
        {
            playerRb.linearVelocityY = 0f;
            playerRb.AddForceY(jumpForce, ForceMode2D.Impulse);
            movementDir = 0;
        }
        else
        {
            return;
        }
    }
    
    void Interaction(InputAction.CallbackContext context)
    {
        if (OnPlayerInteraction != null && healthComponent.isAlive)
        {
            OnPlayerInteraction();
        }
    }

    void FixedUpdate()
    {
        if (currentMovementState == MOVEMENT_STATE.GROUNDED && healthComponent.isAlive)
        {
            playerRb.AddForceX(movementDir * movementSpeed, ForceMode2D.Force);
            MovementSpeedLimiter();
        }
    }

    private void OnDisable()
    {
        playerActions.FindAction("Movement").performed -= HandleMovement;
        playerActions.FindAction("Jump").started -= HandleJump;
        playerActions.FindAction("PickUp").performed -= Interaction;
    }
}
