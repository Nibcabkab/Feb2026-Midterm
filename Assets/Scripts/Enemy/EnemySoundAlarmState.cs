using UnityEngine;

public class EnemySoundAlarmState : EnemyState
{
    // Need to add an _alarmLocation to EnemyController Script. I put one here for reference
    Transform _alarmLocation;
    float _distanceToDestination;
    
    public EnemySoundAlarmState(EnemyControllerEX controller) : base(controller) { }

    public override void OnEnter()
    {
        _controller.agent.SetDestination(_alarmLocation.position);
        Debug.Log("Sound Alarm State Entered");
    }

    public override void OnExit()
    {
        Debug.Log("Sound Alarm State Exited, heading to player");
    }

    public override void OnUpdate()
    {
        //Heading to sound the alarm
        if (_alarmLocation != null)
        {
            _distanceToDestination = Vector3.Distance(_controller.transform.position, _alarmLocation.position);

            if (_distanceToDestination < 1)
            {
                Debug.Log("Sounding the alarm!");
                _controller.ChangeState(new EnemyFollowState(_controller));
            }

            _controller.agent.SetDestination(_alarmLocation.position);
        }
        //There is no alarm to sound
        else
        {
            _controller.ChangeState(new EnemyFollowState(_controller));
        }
    }
}
