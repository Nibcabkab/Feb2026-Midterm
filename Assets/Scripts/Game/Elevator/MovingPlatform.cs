using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform elevatorPlatform;
    [SerializeField] private Transform elevatorStart;
    [SerializeField] private Transform elevatorEnd;

    [SerializeField] private float elevatorSpeed;
    [SerializeField] private bool _autoMove;

    private float elevatorProgress;
    private bool elevatorGoingUp = false;

    private void Start()
    {
        elevatorStart.GetComponent<Renderer>().enabled = false;
        elevatorEnd.GetComponent<Renderer>().enabled = false;
    }

    private void FixedUpdate()
    {
        float sign = elevatorGoingUp ? 1 : -1;

        elevatorProgress = Mathf.Clamp(elevatorProgress + (Time.deltaTime * sign * elevatorSpeed), 0, 1);

        elevatorPlatform.position = Vector3.Lerp(elevatorStart.position, elevatorEnd.position, elevatorProgress);

        if (_autoMove)
        {
            if (elevatorProgress >= 1 || elevatorProgress <= 0)
            {
                ToggleElevator();
            }
        }
    }

    public void ToggleElevator()
    {
        elevatorGoingUp = !elevatorGoingUp;
    }
}
