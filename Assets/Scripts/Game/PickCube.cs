using UnityEngine;

public class PickCube : MonoBehaviour, IPickable
{
    Rigidbody _cubeRigidBody;

    private void Start()
    {
        _cubeRigidBody = GetComponent<Rigidbody>();
    }

    public void OnPicked(Transform attachTransform)
    {
        transform.position = attachTransform.position;
        transform.rotation = attachTransform.rotation;
        transform.SetParent(attachTransform);

        _cubeRigidBody.isKinematic = true;
        _cubeRigidBody.useGravity = false;
    }

    public void OnDropped()
    {
        _cubeRigidBody.isKinematic = false;
        _cubeRigidBody.useGravity = true;
        transform.SetParent(null);
    }
}
