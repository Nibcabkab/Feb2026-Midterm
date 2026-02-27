using UnityEngine;
using UnityEngine.Events;

public class ColliderActivator : Activator
{
    private void Start()
    {
        Renderer _renderer = GetComponent<Renderer>();
        _renderer.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Activate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Deactivate();
        }
    }
}
