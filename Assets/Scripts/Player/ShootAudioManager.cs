using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ShootAudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] audioClips;
    [Range (0.0f, 1.0f)]
    [SerializeField] private float _volume;

    public void PlayHotDogPop(Transform playLocation)
    {
        AudioSource.PlayClipAtPoint(audioClips[Random.Range(0, audioClips.Length)], playLocation.position,_volume);
    }
}
