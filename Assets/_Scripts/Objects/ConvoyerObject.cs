using System;
using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{

    [Header("Settings")]
    [SerializeField] private Material _doneMat;
    [SerializeField] private Material _failMat;
    [SerializeField] private Material _pendingMat;

    public bool CanInteract { get; set; } = false;
    
    private bool _qteDone = false;
    
    private Renderer _renderer;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void Interact()
    {
        QTEHandler.Instance.StartQTE();
        _renderer.material = _pendingMat;
    }

    private void Success()
    {
        _qteDone = true;
        _renderer.material = _doneMat;
    }

    private void Fail()
    {
        _qteDone = false;
        _renderer.material = _failMat;
    }
}
