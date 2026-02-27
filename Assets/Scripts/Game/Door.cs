using UnityEngine;
using System.Collections.Generic;
using Unity.AI.Navigation;

public class Door : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    [SerializeField] private List<GameObject> _doorChildren = new List<GameObject>();
    [SerializeField] private GameObject _doorConnector;
    [SerializeField] private Material _unlockedMaterial;
    [SerializeField] private Material _lockedMaterial;

    [SerializeField] private bool _locked = false;

    private bool _doorOpen = false;
    private NavMeshLink _navMeshLink;
    private DoorAudio _doorAudio;

    private void Start()
    {
        _navMeshLink = _doorConnector.GetComponent<NavMeshLink>();
        _doorAudio = GetComponent<DoorAudio>();

        if (_locked)
        {
            LockDoor();
        }
        else
        {
            UnlockDoor();
        }
    }

    public void LockDoor()
    {
        _locked = true;
        foreach (GameObject child in _doorChildren)
        {
            child.GetComponent<MeshRenderer>().material = _lockedMaterial;
        }
        
    }

    public void UnlockDoor()
    {
        _locked = false;
        foreach (GameObject child in _doorChildren)
        {
            child.GetComponent<MeshRenderer>().material = _unlockedMaterial;
        }
    }

    public void OpenDoor()
    {
        if (_doorOpen || _locked)
        {
            return;
        }
        _doorOpen = true;
        _animator.SetBool("Open", true);
        _navMeshLink.activated = true;
        _doorAudio.PlayDoorOpenSound();
    }

    public void CloseDoor()
    {
        if (!_doorOpen)
        {
            return;
        }
        _doorOpen = false;
        _animator.SetBool("Open", false);
        _navMeshLink.activated = false;
        _doorAudio.PlayDoorCloseSound();
    }

    
}
