using UnityEngine;

public abstract class Actor : MonoBehaviour, IDamageable
{
    public Health health = new Health();

    protected string _name;

    //Constructors
    public Actor() { }
    public Actor(float _maxHealth)
    {
        health = new Health(_maxHealth);
    }
    public Actor(float _maxHealth, string name = "")
    {
        health = new Health(_maxHealth);
        _name = name;
    }

    protected virtual void Knockout()
    {
        Debug.Log($"{_name} has been knocked out");
    }

    public virtual void ApplyDamage(float damage)
    {
        health.ChangeHealth(-damage);
        if (health.GetHealth() <= 0)
        {
            Knockout();
        }
    }
}
