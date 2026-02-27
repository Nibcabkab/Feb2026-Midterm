using UnityEngine;

public class EnemyAttackState : EnemyState
{
    private float _distanceToPlayer;

    public EnemyAttackState(EnemyControllerEX controller) : base(controller) { }

    public override void OnEnter()
    {
        Debug.Log("Attack State Entered");
    }

    public override void OnExit()
    {
        Debug.Log("Attack State Exited");
    }

    public override void OnUpdate()
    {
        if(_controller.player != null)
        {
            _distanceToPlayer = Vector3.Distance(_controller.transform.position, _controller.player.position);

            if(_distanceToPlayer > 2)
            {
                _controller.ChangeState(new EnemyFollowState(_controller));
            }

            _controller.agent.SetDestination(_controller.player.position);
        }
        else
        {
            _controller.ChangeState(new EnemyIdleState(_controller));
        }
    }
}
