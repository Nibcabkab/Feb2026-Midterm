using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    public PooledObject _objectToPool;
    public int _startSize;

    [SerializeField] private List<PooledObject> _inactivePool = new List<PooledObject>();
    [SerializeField] private List<PooledObject> _activePool = new List<PooledObject>();

    private PooledObject _tempObject;

    void Start()
    {
        for(int i = 0;  i < _startSize; i++)
        {
            AddNewObject();
        }
    }

    void AddNewObject()
    {
        _tempObject = Instantiate(_objectToPool, transform);
        _tempObject.gameObject.SetActive(false);
        _tempObject.SetObjectPool(this);
        _inactivePool.Add(_tempObject);
    }

    public PooledObject GetPooledObject()
    {
        PooledObject objectToGet;
        if (_inactivePool.Count > 0 )
        {
            objectToGet = _inactivePool[0];
            _activePool.Add(objectToGet);
            _inactivePool.Remove(objectToGet);
        }
        else
        {
            AddNewObject();
            objectToGet = GetPooledObject();
        }

        objectToGet.gameObject.SetActive(true);
        objectToGet.ResetObject();
        return objectToGet;
    }

    public void DestroyPooledObject(PooledObject objectToDestroy, float time = 0)
    {
        if (time == 0)
        {
            objectToDestroy.Destroy();
        }
        else
        {
            objectToDestroy.Destroy(time);
        }
    }

    public void RestoreObject(PooledObject objectToRestore)
    {
        objectToRestore.gameObject.SetActive(false);
        _inactivePool.Add(objectToRestore);
        _activePool.Remove(objectToRestore);
    }
}
