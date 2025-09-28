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

    private void Start()
    {
        ConvoyerObject.OnInteract += SetToWork;
        SceneTransition.Instance.OnTransitionOnGoing += ClearStack;
        SceneTransition.Instance.OnTransitionEnd += StartProducing;
    }

    private void ClearStack()
    {
        for (int i = 0; i < _spawnPositions.Count; i++)
        {
            ConvoyerObjectStack stack = _spawnPositions[i];
            if (stack.ConvoyerObject != null)
            {
                Destroy(stack.ConvoyerObject.gameObject);
                stack.ConvoyerObject = null;
            }
            stack.isTaken = false;
            _spawnPositions[i] = stack;
        }
    }

    private void StartProducing()
    {
        StartCoroutine(SpawnObject());
    }

    private void SetToWork(ConvoyerObject convoyerObject)
    {
        convoyerObject.transform.parent.position = _convoyerObjectWorkPos.position;
        
        // Debug.Log($"Je cherche {convoyerObject.name}, instanceID={convoyerObject.GetInstanceID()}");
        //
        // for (int i = 0; i < _spawnPositions.Count; i++)
        // {
        //     if (_spawnPositions[i].ConvoyerObject != null)
        //         Debug.Log($"Slot {i} contient {_spawnPositions[i].ConvoyerObject.name}, instanceID={_spawnPositions[i].ConvoyerObject.GetInstanceID()}");
        //     else
        //         Debug.Log($"Slot {i} est vide");
        // }
        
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

                ConvoyerObjectStack stack = _spawnPositions[i];
                stack.ConvoyerObject = convoyerObj;
                stack.isTaken = true;
                _spawnPositions[i] = stack;

                break;
            }
        }
        
        StartCoroutine(SpawnObject());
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
