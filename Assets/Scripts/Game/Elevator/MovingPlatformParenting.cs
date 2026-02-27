using UnityEngine;

public class MovingPlatformParenting : MonoBehaviour
{
    private void OnTriggerEnter(Collider collider)
    {
        collider.transform.SetParent(this.transform, true);
    }

    private void OnTriggerExit(Collider other)
    {
        other.transform.SetParent(null, true);
    }
}
