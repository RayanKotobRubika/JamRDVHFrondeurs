using System;
using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{

    [Header("Settings")]
    [SerializeField] private Material _doneMat;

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
    }
}
