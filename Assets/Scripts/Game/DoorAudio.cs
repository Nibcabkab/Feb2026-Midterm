using UnityEngine;

public class DoorAudio : MonoBehaviour
{
    [SerializeField] private AudioClip _doorOpen;
    [SerializeField] private AudioClip _doorClose;

    public void PlayDoorOpenSound()
    {
        AudioSource.PlayClipAtPoint(_doorOpen,transform.position);
    }

    public void PlayDoorCloseSound()
    {
        AudioSource.PlayClipAtPoint(_doorClose, transform.position);
    }
}
