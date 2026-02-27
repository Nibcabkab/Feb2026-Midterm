using UnityEngine;

public class PressurePlateActivator : Activator
{
    [SerializeField] private LayerMask _pickupLayer;

    private Animator _animator;
    private int _currentActivators = 0;

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        //collision detected
        Debug.Log("Collision on Pressure Plate");

        //if correct object is placed on plate
        if (collision.gameObject.CompareTag("PickCube"))
        {
            _currentActivators++;
            Debug.Log($"Activator added to pressure plate. Current Activators {_currentActivators}");

            Activate();
            _animator.SetBool("Pressed", true);
        }
        
    }

    private void OnCollisionExit(Collision collision)
    {
        //object removed
        if (collision.gameObject.CompareTag("PickCube"))
        {
            _currentActivators--;
            Debug.Log($"Activator removed from pressure plate. Current Activators {_currentActivators}");

            if (_currentActivators == 0)
            {
                Deactivate();
                _animator.SetBool("Pressed", false);
            }
        }

        
    }
}
