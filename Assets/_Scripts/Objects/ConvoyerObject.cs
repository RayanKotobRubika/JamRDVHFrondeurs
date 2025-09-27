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
        Debug.Log("Interact called on: " + gameObject.name);
        _qteDone = true;
        _renderer.material = _doneMat;
    }
}
