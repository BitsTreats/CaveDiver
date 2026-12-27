using UnityEngine;

public class RepeatShootingHazard : MonoBehaviour
{
    [SerializeField] private ActiovationArea trigger;
    [SerializeField] private GeneralObjectPool projectilePool;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Transform projectileShootDir;
    [SerializeField] private Transform projectileSpawnLocation;
    [SerializeField] private Timer coolDownTimer;
    [SerializeField] private float rotationSpeed;

    private Vector3 currentPlayerPosition;
    private bool isHazardActive = false;

    private void Awake()
    {
        coolDownTimer.OnTimerTimeOut += ShootProjectile;
        HiveMind.PlayerPositionChange += UpdatePlayerPos;
        trigger.OnAreaEnter += ActivateOrDeactivateHazard;
        trigger.OnAreaExit += ActivateOrDeactivateHazard;
    }

    private void Start()
    {
        projectilePool.CreatePooledObjects();
    }

    void UpdatePlayerPos(Vector3 playerPos)
    {
        currentPlayerPosition = playerPos;
    }

    private void ShootProjectile()
    {
        GameObject newProjectile = projectilePool.GetObjectFromPool();
        newProjectile.transform.position = projectileSpawnLocation.position;
        Vector2 shootDir = (projectileShootDir.position - gameObject.transform.position).normalized;
        newProjectile.GetComponentInChildren<Rigidbody2D>().AddForce(shootDir * projectileSpeed, ForceMode2D.Impulse);
    }

    void RotateTowardsPlayer()
    {
        Vector3 lookDir = currentPlayerPosition - gameObject.transform.position;
        float lookAngle = Vector2.SignedAngle(Vector2.up, lookDir);
        float clampedAngle = Mathf.Clamp(lookAngle, -30, 30);
        Quaternion targetRotation = Quaternion.Euler(0, 0, clampedAngle);
        gameObject.transform.rotation = Quaternion.RotateTowards(gameObject.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void RotateDoDefault()
    {
        Vector3 lookDir = trigger.transform.position - gameObject.transform.position;
        float lookAngle = Vector2.SignedAngle(lookDir, Vector2.up);
        Quaternion targetRotation = Quaternion.Euler(0, 0, lookAngle);
        gameObject.transform.rotation = Quaternion.RotateTowards(gameObject.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    void ActivateOrDeactivateHazard()
    {
        if (!isHazardActive)
        {
            coolDownTimer.StartTimer();
            isHazardActive = true;
        }
        else if (isHazardActive)
        {
            coolDownTimer.StopTimer();
            isHazardActive = false;
        }
    }

    private void FixedUpdate()
    {
        if (isHazardActive)
        {
            RotateTowardsPlayer();
        }
        else if (!isHazardActive)
        {
            RotateDoDefault();
        }
    }

    private void OnDestroy()
    {
        coolDownTimer.OnTimerTimeOut -= ShootProjectile;
        HiveMind.PlayerPositionChange -= UpdatePlayerPos;
        trigger.OnAreaEnter -= ActivateOrDeactivateHazard;
        trigger.OnAreaExit -= ActivateOrDeactivateHazard;
    }
}
