using System;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private InputMap inputMap;
    
    public Vector2 Move { get; private set; }
    public event Action OnClick;

    protected override void Awake()
    {
        base.Awake();
        inputMap = new InputMap();
    }

    private void OnEnable()
    {
        inputMap.Player.Enable();
        
        inputMap.Player.Movement.performed += ctx => Move = ctx.ReadValue<Vector2>();
        inputMap.Player.Movement.canceled += ctx => Move = Vector2.zero;
        
        inputMap.Player.Click.performed += ctx => OnClick?.Invoke();
    }
    
    private void OnDisable()
    {
        inputMap.Player.Disable();
    }

    public void EnableCharacterMovement()
    {
        inputMap.Player.Enable();
    }

    public void DisableCharacterMovement()
    {
        inputMap.Player.Disable();
    }

}
