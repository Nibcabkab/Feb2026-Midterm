using UnityEngine;
using UnityEngine.InputSystem.XR;

public class TurretAttackState : TurretState
{
    private float damagePerSecond;
    
    public TurretAttackState(TurretController controller) : base(controller) { }

    public override void OnEnter()
    {
        Debug.Log("Attack state entered");
    }

    public override void OnExit()
    {
        Debug.Log("Attack state exited");
    }

    public override void OnUpdate(RaycastHit hitObject)
    {
        Debug.Log("Attacking!");
        
        //if line intersects with something damageable...
        if (hitObject.transform.gameObject.TryGetComponent<IDamageable>(out var damageable))
        {
            //damage it
            damageable.ApplyDamage(_controller.GetDamage() * Time.deltaTime);
        }
        else
        {
            //go back to idle
            _controller.ChangeState(new TurretIdleState(_controller));
        }
    }
}

