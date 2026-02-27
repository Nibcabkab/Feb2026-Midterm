using UnityEngine;
using UnityEngine.Events;

public class PlayerManager : Actor
{
    public UnityEvent<float> OnHealthUpdate;
    
    private void Start()
    {
        _name = gameObject.name;
        health = new Health(100, 100);
        OnHealthUpdate?.Invoke(health.GetHealth());
    }

    public override void ApplyDamage(float damage)
    {
        health.ChangeHealth(-damage);
        OnHealthUpdate?.Invoke(health.GetHealth());

        if (health.GetHealth() <= 0)
        {
            Knockout();
        }
    }

    protected override void Knockout()
    {
        GameManager.GetInstance().ChangeState(GameManager.GameState.GameOver);
    }
}
