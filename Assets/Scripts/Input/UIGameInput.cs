using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public sealed class UIGameInput : IGameInput
{
    private InputActionMap _inputSystem;

    private InputAction _mousePositionAction;

    private Vector3 _mousePosition = Vector3.zero;

    public Vector3 MousePosition => _mousePosition;

    [Inject]
    public void Constructor(InputActionAsset inputSystem)
    {
        _inputSystem = inputSystem.FindActionMap("Game");
        _mousePositionAction = _inputSystem.FindAction("Point");
        Enable();
    }

    private void UpdateMousePosition(InputAction.CallbackContext context)
    {
        _mousePosition = context.ReadValue<Vector2>();
        _mousePosition.z = 0;
    }

    public void Enable()
    {
        _inputSystem.Enable();
        _mousePositionAction.performed += UpdateMousePosition;
    }

    public void Disable()
    {
        _mousePositionAction.performed -= UpdateMousePosition;
        _inputSystem.Disable();
    }
}