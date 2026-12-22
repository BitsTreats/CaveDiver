using UnityEngine;

public class RepeatShootingHazard : MonoBehaviour
{
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private GameObject projectile;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Transform projectileShootDir;
    [SerializeField] private Transform projectileSpawnLocation;
    [SerializeField] private Timer coolDownTimer;

    private Vector3 currentPlayerPosition;

    private void Awake()
    {
        coolDownTimer.OnTimerTimeOut += ShootProjectile;
        HiveMind.PlayerPositionChange += UpdatePlayerPos;
    }

    void UpdatePlayerPos(Vector3 playerPos)
    {
        currentPlayerPosition = playerPos;
    }

    private void ShootProjectile()
    {
        GameObject newProjectile = Instantiate(projectile, projectileSpawnLocation.position, projectileShootDir.rotation);
        Vector2 shootDir = (projectileShootDir.position - gameObject.transform.position).normalized;
        newProjectile.GetComponentInChildren<Rigidbody2D>().AddForce(shootDir * projectileSpeed, ForceMode2D.Impulse);
    }

    void RotateTowardsPlayer()
    {
        Vector3 lookDir = currentPlayerPosition - gameObject.transform.position;
        float lookAngle = Vector2.SignedAngle(Vector2.up, lookDir);
        float clampedAngle = Mathf.Clamp(lookAngle, -30, 30);
        gameObject.transform.eulerAngles = new Vector3(0, 0, clampedAngle);
    }

    private void Start()
    {
        coolDownTimer.StartTimer();
    }

    private void Update()
    {
        RotateTowardsPlayer();
    }

    private void OnDestroy()
    {
        coolDownTimer.OnTimerTimeOut -= ShootProjectile;
        HiveMind.PlayerPositionChange -= UpdatePlayerPos;
    }
}
