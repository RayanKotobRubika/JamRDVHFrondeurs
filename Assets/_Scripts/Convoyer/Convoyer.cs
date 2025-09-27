using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct ConvoyerObjectStack
{
    public Transform Position;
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
        //StartCoroutine(SpawnObjectAndMove());
        StartCoroutine(SpawnObject());
    }

    private IEnumerator SpawnObject()
    {
        
        //int r = Random.Range(0, _landingPoints.Count);
        
        // GameObject spawnedObject = Instantiate(_convoyerObjectPrefab, _landingPoints[r].position, Quaternion.identity);
        // ConvoyerObject conveyorObj = spawnedObject.GetComponentInChildren<ConvoyerObject>();
        // conveyorObj.CurrentState = ConvoyerObjectState.Idle;
        // conveyorObj.CanInteract = true;
        
        yield return new WaitForSeconds(_delayBeforeSpawn);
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
