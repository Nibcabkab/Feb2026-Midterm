using UnityEngine;

public class TurretIdleState : TurretState
{
    public TurretIdleState(TurretController controller) : base(controller) { }

    public override void OnEnter()
    {
        Debug.Log("Idle state entered");
    }

    public override void OnExit()
    {
        Debug.Log("Idle state entered");
    }

    public override void OnUpdate(RaycastHit hitObject)
    {
        //if line intersects with something damageable...
        if (hitObject.collider.gameObject.TryGetComponent<IDamageable>(out _))
        {
            //  enter attack state
            _controller.ChangeState(new TurretAttackState(_controller));
        }
    }
}
