using UnityEngine;
using UnityEngine.Events;


public abstract class Activator : MonoBehaviour
{
    public UnityEvent activate;
    public UnityEvent deactivate;

    protected void Activate()
    {
        activate?.Invoke();
    }

    protected void Deactivate()
    {
        deactivate?.Invoke();
    }

}
