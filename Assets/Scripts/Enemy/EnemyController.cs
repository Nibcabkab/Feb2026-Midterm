using UnityEngine;
using UnityEngine.AI;

public class EnemyControllerEX : MonoBehaviour
{
    [SerializeField] public Transform[] targetPoints;
    [SerializeField] public Transform enemyEye;
    [SerializeField] public float playerCheckDistance;
    [SerializeField] public float checkRadius = 0.4f;

    [HideInInspector] public Transform player;
    [HideInInspector] public NavMeshAgent agent;

    private EnemyState _currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        _currentState = new EnemyIdleState(this);
        _currentState.OnEnter();
    }

    void Update()
    {
        _currentState.OnUpdate();
    }

    public void ChangeState(EnemyState newState)
    {
        _currentState.OnExit();
        _currentState = newState;
        _currentState.OnEnter();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        if (enemyEye == null)
            return;

        Gizmos.DrawWireSphere(enemyEye.position, checkRadius);
        Gizmos.DrawWireSphere(enemyEye.position + enemyEye.forward * playerCheckDistance, checkRadius);
        Gizmos.DrawLine(enemyEye.position, enemyEye.position + enemyEye.forward * playerCheckDistance);
    }
}
