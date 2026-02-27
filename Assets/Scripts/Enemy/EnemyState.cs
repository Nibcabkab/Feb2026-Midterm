using UnityEngine;

public abstract class EnemyState
{
    protected EnemyControllerEX _controller;

    public EnemyState(EnemyControllerEX controller)
    {
        _controller = controller;
    }

    public abstract void OnEnter();
    public abstract void OnExit();
    public abstract void OnUpdate();
}
