using UnityEngine;

public class Health
{
    private float maxHealth;
    private float currentHealth;

    public Health() { }
    public Health(float _maxHealth)
    {
        this.maxHealth = _maxHealth;
    }
    public Health(float _currentHealth, float _maxHealth = 100)
    {
        this.maxHealth = _maxHealth;
        this.currentHealth = _currentHealth;
    }

    public void ChangeHealth(float value)
    {
        currentHealth += value;
        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
            return;
        }
    }

    public float GetHealth()
    {
        return currentHealth;
    }
}
