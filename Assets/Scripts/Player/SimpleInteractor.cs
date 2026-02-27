using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class SimpleInteractor : Interactor
{
    [Header("Interact")]
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _interactionLayer;
    [SerializeField] private float _interactionDistance;

    public UnityEvent defaultCrosshair;
    public UnityEvent activeCrosshair;

    private ISelectable _selectable;

    public override void Interact()
    {
        Vector3 screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0);
        Ray ray = _camera.ScreenPointToRay(screenCenter);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, _interactionDistance, _interactionLayer))
        {
            _selectable = hitInfo.transform.GetComponent<ISelectable>();
            
            if (_selectable != null)
            {
                _selectable.OnHoverEnter();
                activeCrosshair?.Invoke();

                if (_input.activatePressed)
                {
                    _selectable.OnSelect();
                }
            }
        }

        if (hitInfo.transform == null && _selectable != null)
        {
            _selectable.OnHoverExit();
            _selectable = null;
            defaultCrosshair?.Invoke();
        }
    }
}
