using System;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private InputMap _inputMap;
    
    public Vector2 Move { get; private set; }
    public Vector2 Look { get; private set; }
    public event Action OnClick;
    
    public event Action OnPause;

    protected override void Awake()
    {
        base.Awake();
        _inputMap = new InputMap();
    }

    private void OnEnable()
    {
        _inputMap.Player.Enable();
        _inputMap.Global.Enable();
        
        // Player Input section
        
        _inputMap.Player.Movement.performed += ctx => Move = ctx.ReadValue<Vector2>();
        _inputMap.Player.Movement.canceled += ctx => Move = Vector2.zero;
        
        _inputMap.Player.Camera.performed += ctx => Look = ctx.ReadValue<Vector2>();
        _inputMap.Player.Camera.canceled += ctx => Look = Vector2.zero;
        
        _inputMap.Player.Click.performed += ctx => OnClick?.Invoke();
        
        // Global Input section
        
        _inputMap.Global.Pause.performed += ctx => OnPause?.Invoke();
    }
    
    private void OnDisable()
    {
        _inputMap.Player.Disable();
        _inputMap.Global.Disable();
    }

    public void EnableController()
    {
        _inputMap.Player.Enable();
    }

    public void DisableController()
    {
        _inputMap.Player.Disable();
    }

    public void DisableGlobalInput()
    {
        _inputMap.Global.Disable();
    }

    public void EnableGlobalInput()
    {
        _inputMap.Global.Enable();
    }

    public void DisableEverything()
    {
        _inputMap.Player.Disable();
        _inputMap.Global.Disable();
    }

    public void EnableEverything()
    {
        _inputMap.Player.Enable();
        _inputMap.Global.Enable();
    }
}
