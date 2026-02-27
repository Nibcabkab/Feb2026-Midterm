using UnityEngine;

[RequireComponent (typeof(Camera))]
public class CameraMovementBehaviour : MonoBehaviour
{
    [SerializeField] private PlayerInput _input;

    [Header("Player Turn")]
    [SerializeField] private float _turnSpeed;
    [SerializeField] private bool _invertMouseY;

    private float _camXRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        RotateCamera();
    }

    private void RotateCamera()
    {
        _camXRotation += Time.deltaTime * _input.lookVector.y * _turnSpeed * (_invertMouseY ? 1 : -1);
        _camXRotation = Mathf.Clamp(_camXRotation, -85f, 85f);

        transform.localRotation = Quaternion.Euler(_camXRotation, 0, 0);
    }
}
