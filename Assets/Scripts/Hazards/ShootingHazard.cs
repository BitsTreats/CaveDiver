using UnityEngine;

public class ShootingHazard : MonoBehaviour
{
    [SerializeField] private HazardTrigger trigger;
    [SerializeField] private GameObject projectile;
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Transform projectileShootDir;
    [SerializeField] private Transform projectileSpawnLocation;

    private void Awake()
    {
        trigger.OnHazardTriggered += ShootProjectile;
    }

    private void ShootProjectile()
    {
        GameObject newProjectile = Instantiate(projectile, projectileSpawnLocation.position, projectileShootDir.rotation);
        Vector2 shootDir = projectileShootDir.position - gameObject.transform.position;
        newProjectile.GetComponentInChildren<Rigidbody2D>().AddForce(shootDir.normalized * projectileSpeed, ForceMode2D.Impulse);
    }

    private void OnDestroy()
    {
        trigger.OnHazardTriggered -= ShootProjectile;
    }
}
