using System;
using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{

    [Header("Settings")]
    [SerializeField] private Material _doneMat;
    [SerializeField] private Material _failMat;
    [SerializeField] private Material _pendingMat;

    public bool CanInteract { get; set; } = true;

    public ConvoyerObjectState CurrentState { get; set; } = ConvoyerObjectState.Traveling;
    
    private Renderer _renderer;

    public static Action<ConvoyerObject> OnCompletion;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void Interact()
    {
        QTEHandler.Instance.StartQTE();

        QTEHandler.Instance.OnQTESuccess += Success;
        QTEHandler.Instance.OnQTEFail += Fail;

        CurrentState = ConvoyerObjectState.Pending;
        CanInteract = false;
        
        _renderer.material = _pendingMat;
    }

    private void Success()
    {
        QTEHandler.Instance.OnQTESuccess -= Success;
        QTEHandler.Instance.OnQTEFail -= Fail;
        
        CurrentState = ConvoyerObjectState.Success;
        CanInteract = false;
        
        OnCompletion?.Invoke(this);
        
        _renderer.material = _doneMat;
    }

    private void Fail()
    {
        QTEHandler.Instance.OnQTESuccess -= Success;
        QTEHandler.Instance.OnQTEFail -= Fail;
        
        CurrentState = ConvoyerObjectState.Fail;
        CanInteract = true;

        _renderer.material = _failMat;
    }
}
