using UnityEngine;
using UnityEngine.Events;

public class PooledObject : MonoBehaviour
{
    [SerializeField] private UnityEvent OnReset;

    ObjectPool _pool;

    private float _timer;
    private bool _setToDestroy = false;
    private float _destroyTime = 0;

    public void SetObjectPool(ObjectPool pool)
    {
        _pool = pool;
        _timer = 0;
        _destroyTime = 0;
        _setToDestroy = false;
    }

    public void ResetObject()
    {
        OnReset?.Invoke();
    }

    void Update()
    {
        if (_setToDestroy)
        {
            _timer += Time.deltaTime;

            if ( _timer >= _destroyTime )
            {
                _setToDestroy = false;
                _timer = 0;
                Destroy();
            }
        }
    }

    public void Destroy()
    {
        if(_pool != null)
        {
            _pool.RestoreObject(this);
        }
    }

    public void Destroy(float time)
    {
        _setToDestroy = true;
        _destroyTime = time;
    }
}
