using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _movementSpeed = 2f;
    [SerializeField] private float _mouseSensitivity = 1f;
    [SerializeField] private float _lookAtSmoothSpeed = 5f;

    [Header("References")]
    [SerializeField] private Transform _playerBody;
    [SerializeField] private CinemachineCamera _playerCamera;

    private Rigidbody _rigidbody;
    private InputManager _inputManager;

    private float xRotation = 0f;
    private float verticalClamp = 90f;

    private Transform _currentLookAtTarget;
    private float _lookAtYOffset = .5f;
    private GameObject _lookAtPoint;
    private ConvoyerObject _seletectedConvoyer;

    public Action<ConvoyerObject> OnCameraLand;

    private bool _hasCameraLanded = false;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _inputManager = InputManager.Instance;
        _inputManager.OnClick += Click;

        GameManager.Instance.ToggleCursor(false);
    }

    private void FixedUpdate()
    {
        HandleMovement();
        HandleLookAtSmooth();
    }

    private void HandleMovement()
    {
        Vector2 moveInput = _inputManager.Move;
        Vector2 lookInput = _inputManager.Look;

        // Déplacement
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        move = transform.TransformDirection(move) * _movementSpeed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(_rigidbody.position + move);

        _playerBody.Rotate(Vector3.up * lookInput.x * _mouseSensitivity);

        xRotation -= lookInput.y * _mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp - 40);
        _playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    private void HandleLookAtSmooth()
    {
        if (_currentLookAtTarget == null) return;

        Vector3 dir = (_currentLookAtTarget.position + Vector3.up * _lookAtYOffset) - _playerBody.position;
        Vector3 dirH = new Vector3(dir.x, 0f, dir.z);

        if (dirH.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dirH);
            _playerBody.rotation = Quaternion.Slerp(
                _playerBody.rotation,
                targetRot,
                Time.fixedDeltaTime * _lookAtSmoothSpeed
            );
            
            float angle = Quaternion.Angle(_playerBody.rotation, targetRot);
            if (_hasCameraLanded == false && angle < 1f)
            {
                _hasCameraLanded = true;
                OnCameraLand?.Invoke(_seletectedConvoyer);
            }
        }

        Vector3 localDir = _playerBody.InverseTransformDirection(dir.normalized);
        float targetPitch = Mathf.Atan2(localDir.y, localDir.z) * Mathf.Rad2Deg;

        xRotation = Mathf.Lerp(xRotation, targetPitch, Time.fixedDeltaTime * _lookAtSmoothSpeed);
        _playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    private void Click()
    {
        Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward * 1.5f);

        if (Physics.Raycast(ray, out RaycastHit hit, 3f))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null && interactable.CanInteract)
                interactable.Interact();
        }
    }

    public void LookAtPendingObject(ConvoyerObject target)
    {
        if (target == null) return;

        _seletectedConvoyer = target;
        _inputManager.DisableController();

        _lookAtPoint = new GameObject("LookAtOffset");
        _lookAtPoint.transform.position = target.transform.position - new Vector3(0, 1f, 0);
        
        _currentLookAtTarget = _lookAtPoint.transform;
    }

    public void ClearLookAt()
    {
        _inputManager.EnableController();
        Destroy(_lookAtPoint);
        _currentLookAtTarget = null;
        _playerCamera.LookAt = null;
        _hasCameraLanded = false;
    }
}
