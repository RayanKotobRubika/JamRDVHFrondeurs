using System;
using System.Collections;
using UnityEngine;

public class ConvoyerObject : MonoBehaviour, IInteractable
{

    [Header("Settings")]
    [SerializeField] private Material _doneMat;
    [SerializeField] private Material _failMat;
    [SerializeField] private Material _pendingMat;
    [SerializeField] private ParticleSystem _sparkles;
    [SerializeField] private ParticleSystem _spawnParticles;

    public bool CanInteract { get; set; } = true;
    
    public ParticleSystem SpawnParticles { get => _spawnParticles; private set => _spawnParticles = value; }

    public ConvoyerObjectState CurrentState { get; set; } = ConvoyerObjectState.Traveling;
    
    private Renderer _renderer;

    public static Action<ConvoyerObject> OnInteract;
    public static Action<ConvoyerObject> OnCompletion;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
        GameManager.Instance.GetPlayerController().OnCameraLand += CallStartQTE;
    }

    private void OnDisable()
    {
        if(GameManager.Instance != null)
            GameManager.Instance.GetPlayerController().OnCameraLand -= CallStartQTE;
    }

    public void Interact()
    {
        OnInteract?.Invoke(this);
        GameManager.Instance.CurrentObjectCount--;
        _renderer.material = _pendingMat;
        CanInteract = false;
        CurrentState = ConvoyerObjectState.Pending;
        AudioManager.Instance.PlaySound("Player", "QTEStart");
    }

    private void Success()
    {
        if (CurrentState != ConvoyerObjectState.Pending) return;
        GameManager.Instance.GetPlayerController().ClearLookAt();
        _sparkles.transform.parent = null;
        _sparkles.transform.position = gameObject.transform.position + new Vector3(0, 0.15f, 0);
        _sparkles.transform.localScale = new Vector3(1f, 1f, 1f);
        _sparkles.Play();
        var main = _sparkles.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        QTEHandler.Instance.OnQTESuccess -= Success;
        QTEHandler.Instance.OnQTEFail -= Fail;
        
        CurrentState = ConvoyerObjectState.Success;
        CanInteract = false;
        
        GameManager.Instance.createObject.CraftObject();
        
        OnCompletion?.Invoke(this);
        _renderer.material = _doneMat;
        Destroy(gameObject.transform.parent.gameObject);
    }

    private void Fail()
    {
        CurrentState = ConvoyerObjectState.Fail;

        _renderer.material = _failMat;
        CurrentState = ConvoyerObjectState.Pending;
    }

    private void CallStartQTE(ConvoyerObject convoyerObject)
    {
        if (convoyerObject != this || CurrentState != ConvoyerObjectState.Pending) return;
        StartCoroutine(WaitThenStart());
    }
    
    private IEnumerator WaitThenStart()
    {
        yield return new WaitForSeconds(0.5f);
        QTEHandler.Instance.OnQTESuccess += Success;
        QTEHandler.Instance.OnQTEFail += Fail;
        QTEHandler.Instance.StartQTE();
    }
    
    private void Update()
    {
        if (CurrentState == ConvoyerObjectState.Pending && TimeManager.Instance.Timer <= 0)
        {
            CancelAndDestroy();
        }
    }

    public void CancelAndDestroy()
    {
        QTEHandler.Instance.CancelQTE();

        _renderer.material = _failMat; // optional feedback
        CurrentState = ConvoyerObjectState.Fail;
        CanInteract = false;

        OnCompletion?.Invoke(this);
        Destroy(gameObject.transform.parent.gameObject);
    }

}
