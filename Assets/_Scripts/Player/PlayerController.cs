using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _movementSpeed = 2.0f;
    [SerializeField] private float _cameraSensitivity = 1.0f;

    [Header("References")]
    [SerializeField] private Transform _playerBody;
    [SerializeField] private Camera _playerCamera;

    private float verticalClamp = 80f;
    private float xRotation = 0f;
    
    private InputManager _inputManager;
    
    private Rigidbody _rigidbody;

    private void Start()
    {
        _inputManager = InputManager.Instance;

        _inputManager.OnClick += Click;
        
        _rigidbody = GetComponent<Rigidbody>();
        
        GameManager.Instance.ToggleCursor(false);
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = _inputManager.Move;
        Vector2 lookInput = _inputManager.Look;

        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        move = transform.TransformDirection(move);
        move *= _movementSpeed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(_rigidbody.position + move);
        
        _playerBody.Rotate(Vector3.up * lookInput.x * _cameraSensitivity);
        
        xRotation -= lookInput.y * _cameraSensitivity;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
        
        _playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    private void Click()
    {
        Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if(interactable != null && interactable.CanInteract == true)
                interactable.Interact();
        }
    }
}
