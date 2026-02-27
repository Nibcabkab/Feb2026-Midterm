using UnityEngine;

public class ShootInteractor : Interactor
{
    [SerializeField] private Input _inputType;

    [Header("Shoot")]
    [SerializeField] private ObjectPool _pool;
    [SerializeField] private float _shootVelocity;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private PlayerMovementBehaviour _movementBehaviour;
    [SerializeField] private ShootAudioManager _shootAudioManager;

    private float _finalShootVelocity;
    public enum Input
    {
        Primary, Secondary
    }
    
    public override void Interact()
    {
        if (IsShootPressed())
        {
            Shoot();
        }
    }

    private bool IsShootPressed()
    {
        bool primary = _inputType == Input.Primary && _input.primaryShootPressed;

        return primary;
    }

    private void Shoot()
    {
        _finalShootVelocity = _movementBehaviour.GetForwardSpeed() + _shootVelocity;

        _shootAudioManager.PlayHotDogPop(_shootPoint);

        PooledObject pooledBullet = _pool.GetPooledObject();
        pooledBullet.gameObject.SetActive(true);
        
        Rigidbody bullet = pooledBullet.GetComponent<Rigidbody>();
        bullet.transform.position = _shootPoint.position;
        bullet.linearVelocity = _shootPoint.forward * _finalShootVelocity;

        _pool.DestroyPooledObject(pooledBullet, 5.0f);
    }
}
