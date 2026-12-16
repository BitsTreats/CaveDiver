using UnityEngine;

public class HealthComponent : MonoBehaviour
{

    [SerializeField] private float maxHealth;
    [SerializeField] private Timer regenCooldown;
    [SerializeField] private float regenAmount;

    public bool isAlive { get; private set; }

    public float currentHealth { get; private set; }

    public delegate void Death();
    public event Death OnDeath;

    void Start()
    {
        currentHealth = maxHealth;
        isAlive = true;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (currentHealth > damageAmount)
        {
            currentHealth -= damageAmount;
            regenCooldown.StartTimer();
        }
        else if (damageAmount > currentHealth)
        {
            currentHealth = 0;
            isAlive = false;
            if (OnDeath != null) OnDeath();
        }
    }

    public void HealDamage(float healAmount)
    {
        if (currentHealth + healAmount < maxHealth)
        {
            currentHealth += healAmount;
        }
        else if(currentHealth + healAmount > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    private void Update()
    {
        if (isAlive && regenCooldown.isFinished && maxHealth >= currentHealth)
        {
            currentHealth += regenAmount * Time.deltaTime;
        }
    }
}
