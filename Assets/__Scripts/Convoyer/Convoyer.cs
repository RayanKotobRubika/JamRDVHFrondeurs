using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[Serializable]
public struct ConvoyerObjectStack
{
    public Transform SpawnTransform;
    public ConvoyerObject ConvoyerObject;
    public bool isTaken;
}

public class Convoyer : MonoBehaviour
{

    [Header("Convoyer settings")]
    [SerializeField] private GameObject _convoyerObjectPrefab;
    [SerializeField] private Transform _convoyerObjectWorkPos;
    [SerializeField] private float _delayBeforeSpawn = 5.0f;
    [SerializeField] private float _timeToLand = 1.5f;
    
    [SerializeField] private List<ConvoyerObjectStack> _spawnPositions;

    private Coroutine _produceCoroutine;

    private void Start()
    {
        //_produceCoroutine = StartCoroutine(SpawnObject());
        ConvoyerObject.OnInteract += SetToWork;
        GameManager.Instance.OnLost += StopProducing;
        GameManager.Instance.OnGameLevelChanged += UpdateProductionSpeed;
        SceneTransition.Instance.OnTransitionBegin += StopProducing;
        SceneTransition.Instance.OnTransitionOnGoing += ClearStack;
        SceneTransition.Instance.OnTransitionEnd += StartProducing;
    }

    private void OnDisable()
    {
        ConvoyerObject.OnInteract -= SetToWork;
        
        if(GameManager.Instance != null)
            GameManager.Instance.OnGameLevelChanged -= UpdateProductionSpeed;

        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.OnTransitionBegin -= StopProducing;
            GameManager.Instance.OnLost -= StopProducing;
            SceneTransition.Instance.OnTransitionOnGoing -= ClearStack;
            SceneTransition.Instance.OnTransitionEnd -= StartProducing;
        }
    }

    private void UpdateProductionSpeed(GameManager.EnumGameAct gameAct)
    {
        switch (gameAct)
        {
            case GameManager.EnumGameAct.Act1:
                _delayBeforeSpawn = 3f;
                break;
            case GameManager.EnumGameAct.Act2:
                _delayBeforeSpawn = 4f;
                break;
            case GameManager.EnumGameAct.Act3:
                _delayBeforeSpawn = 3.5f;
                break;
        }
    }

    private void ClearStack()
    {
        for (int i = 0; i < _spawnPositions.Count; i++)
        {
            ConvoyerObjectStack stack = _spawnPositions[i];
            if (stack.ConvoyerObject != null)
            {
                Destroy(stack.ConvoyerObject.transform.parent.gameObject);
                stack.ConvoyerObject = null;
            }
            stack.isTaken = false;
            _spawnPositions[i] = stack;
        }
        GameManager.Instance.CurrentObjectCount = 0;
    }

    private void StartProducing()
    {
        _produceCoroutine = StartCoroutine(SpawnObject());
    }

    private void StopProducing()
    {
        if (_produceCoroutine != null)
        {
            Debug.Log("Stop producing AAAAAAAAAAAAAAA");
            StopCoroutine(_produceCoroutine);
            ClearStack();
        }
    }

    private void SetToWork(ConvoyerObject convoyerObject)
    {
        convoyerObject.transform.parent.position = _convoyerObjectWorkPos.position;
        
        int index = _spawnPositions.FindIndex(x => x.ConvoyerObject == convoyerObject);
        ConvoyerObjectStack pendingObject = _spawnPositions[index];
        pendingObject.isTaken = false;
        pendingObject.ConvoyerObject = null;
        _spawnPositions[index] = pendingObject;
        GameManager.Instance.GetPlayerController().LookAtPendingObject(convoyerObject);
    }

    private IEnumerator SpawnObject()
    {
        
        yield return new WaitForSeconds(_delayBeforeSpawn);
        
        for (int i = 0; i < _spawnPositions.Count; i++)
        {
            if (!_spawnPositions[i].isTaken)
            {
                GameObject spawnedObject = Instantiate(
                    _convoyerObjectPrefab,
                    _spawnPositions[i].SpawnTransform.position,
                    Quaternion.identity
                );

                ConvoyerObject convoyerObj = spawnedObject.GetComponentInChildren<ConvoyerObject>();
                convoyerObj.CurrentState = ConvoyerObjectState.Idle;
                convoyerObj.CanInteract = true;
                convoyerObj.SpawnParticles.Play();

                ConvoyerObjectStack stack = _spawnPositions[i];
                stack.ConvoyerObject = convoyerObj;
                stack.isTaken = true;
                _spawnPositions[i] = stack;

                GameManager.Instance.CurrentObjectCount++;
                break;
            }
        }
        
        _produceCoroutine = StartCoroutine(SpawnObject());
    }

    private IEnumerator SpawnObjectAndMove()
    {
        // GameObject spawnedObject = Instantiate(_convoyerObjectPrefab, _convoyerObjectSpawnPos.position, Quaternion.identity);
        // ConvoyerObject conveyorObj = spawnedObject.GetComponentInChildren<ConvoyerObject>();
        // conveyorObj.CanInteract = false;

        float elapsedTimeBeforeNextSpawn = 0;
        float elapsedTime = 0;
        
        while (elapsedTime < _timeToLand)
        {
            elapsedTimeBeforeNextSpawn += Time.deltaTime;
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / _timeToLand);
            //spawnedObject.transform.position = Vector3.Lerp(_convoyerObjectSpawnPos.position, _convoyerObjectWorkPos.position, t);
            yield return null;
        }
        
        // spawnedObject.transform.position = _convoyerObjectWorkPos.position;
        // conveyorObj.CurrentState = ConvoyerObjectState.Idle;
        // conveyorObj.CanInteract = true;

        while (elapsedTimeBeforeNextSpawn < _delayBeforeSpawn)
        {
            elapsedTimeBeforeNextSpawn += Time.deltaTime;
            yield return null;
        }
        StartCoroutine(SpawnObjectAndMove());
    }
}
