using UnityEngine;

public class TurretController : MonoBehaviour
{
    [SerializeField] private Transform laserShootPoint;
    [SerializeField] private float laserDistance = 1.0f;
    [SerializeField] private float damage;

    private TurretState _currentState;
    private LineRenderer _lineRenderer;

    void Start()
    {
        _currentState = new TurretIdleState(this);
        _currentState.OnEnter();
        _lineRenderer = GetComponent<LineRenderer>();

        SetupLine(laserShootPoint, laserShootPoint.position + laserShootPoint.forward * laserDistance);
    }

    void Update()
    {
        if (Physics.Raycast(laserShootPoint.position, laserShootPoint.forward, out RaycastHit hitObject, laserDistance))
        {
            UpdateLine(laserShootPoint, hitObject.point);
            _currentState.OnUpdate(hitObject);
        }
        else
        {
            UpdateLine(laserShootPoint, laserShootPoint.position + laserShootPoint.forward * laserDistance);
        }
        
    }

    public float GetDamage()
    {
        return damage;
    }

    public void ChangeState(TurretState newState)
    {
        _currentState.OnExit();
        _currentState = newState;
        _currentState.OnEnter();
    }

    private void SetupLine(Transform startPos, Vector3 endPos)
    {
        
        _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        _lineRenderer.startColor = Color.red;
        _lineRenderer.endColor = Color.red;
        _lineRenderer.startWidth = 0.1f;
        _lineRenderer.endWidth = 0.1f;

        _lineRenderer.SetPosition(0, startPos.position);
        _lineRenderer.SetPosition(1, endPos);
    }

    private void UpdateLine(Transform startPos, Vector3 endPos)
    {
        _lineRenderer.SetPosition(0, startPos.position);
        _lineRenderer.SetPosition(1, endPos);
    }
}
