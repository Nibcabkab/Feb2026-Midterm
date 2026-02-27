using UnityEngine;

[RequireComponent(typeof(Camera))]
public class PlayerLookBehaviour : MonoBehaviour
{
    [SerializeField] PlayerInput _input;

    [Header("Player Look")]
    [SerializeField] private float _lookSpeed;
    [SerializeField] private bool _invertX;
    [SerializeField] private bool _invertY;

    private float _camXRotation;
    private float _camYRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        PlayerLook();
    }

    private void PlayerLook()
    {
        _camXRotation += _input.lookVector.y * _lookSpeed * Time.deltaTime * (_invertY ? 1 : -1);
        _camXRotation = Mathf.Clamp(_camXRotation, -85f, 85f);

        _camYRotation += _input.lookVector.x * _lookSpeed * Time.deltaTime * (_invertX ? -1 : 1);

        _input.transform.localRotation = Quaternion.Euler(0, _camYRotation, 0);
        transform.localRotation = Quaternion.Euler(_camXRotation, 0, 0);
    }
}
