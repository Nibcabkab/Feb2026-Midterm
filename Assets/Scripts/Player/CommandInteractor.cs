using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CommandInteractor : Interactor
{
    Queue<Command> _commands = new Queue<Command>();
    private Command _currentCommand;
    Queue<PooledObject> _markers = new Queue<PooledObject>();
    private PooledObject _currentMarker;

    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Camera _camera;
    [SerializeField] private ObjectPool _markerPool;
    //[SerializeField] private LayerMask _groundLayer;
    //this was working for a full week and a half, but broke for some reason at 1 am so I'm hardcoding it
    private int _groundLayer = 8;

    public override void Interact()
    {
        if (_input.secondaryShootPressed)
        {
            Ray ray = _camera.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0));
            if(Physics.Raycast(ray, out var hitinfo))
            {
                if (hitinfo.transform.gameObject.layer == _groundLayer)
                {
                    PooledObject pooledMarker = _markerPool.GetPooledObject();
                    pooledMarker.gameObject.SetActive(true);

                    _markers.Enqueue(pooledMarker);

                    if (hitinfo.transform.CompareTag("PressurePlate"))
                    {
                        pooledMarker.transform.position = hitinfo.transform.position + new Vector3(0,0.3f,0);

                        _commands.Enqueue(new MoveCommand(_agent, hitinfo.transform.position));
                    }
                    else
                    {
                        pooledMarker.transform.position = hitinfo.point;

                        _commands.Enqueue(new MoveCommand(_agent, hitinfo.point));
                    }
                }
            }
        }

        ProcessCommands();
    }

    void ProcessCommands()
    {
        if(_currentCommand != null && !_currentCommand.IsComplete)
        {
            return;
        }

        if (_commands.Count <= 0 )
        {
            return;
        }

        _currentCommand = _commands.Dequeue();
        _currentCommand.Execute();

        if (_markers.Count != 1)
        {
            _currentMarker = _markers.Dequeue();
            _markerPool.DestroyPooledObject(_currentMarker);
        }
    }
}
