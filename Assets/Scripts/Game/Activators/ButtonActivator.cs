using UnityEngine;

public class ButtonActivator : Activator, ISelectable
{
    [SerializeField] private MeshRenderer _buttonRenderer;
    [SerializeField] private Material _defaultColor;
    [SerializeField] private Material _hoverColor;

    public void OnHoverEnter()
    {
        _buttonRenderer.material = _hoverColor;
    }

    public void OnHoverExit()
    {
        _buttonRenderer.material = _defaultColor;
    }

    public void OnSelect()
    {
        Debug.Log("Button pressed");
        Activate();
    }
}
