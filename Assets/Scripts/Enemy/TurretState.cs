using UnityEngine;

public abstract class TurretState
{
    protected TurretController _controller;

    public TurretState(TurretController controller)
    {
        _controller = controller;
    }

    public abstract void OnEnter();
    public abstract void OnExit();
    public abstract void OnUpdate(RaycastHit hitObject);
}
