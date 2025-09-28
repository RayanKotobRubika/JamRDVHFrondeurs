using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct CreateObjectPrefabByAct
{
    public GameManager.EnumGameAct GameAct;
    public GameObject ObjectToCraft;
}

[Serializable]
public struct WhistleObjectSpawn
{
    public Transform Spawn;
    public bool isTaken;
}

public class CreateObject : MonoBehaviour
{
    public List<CreateObjectPrefabByAct> _objectsToCraft;
    public Transform _wheelSpawnTransform;
    public List<WhistleObjectSpawn> _whistleSpawnTransforms;
    public List<WhistleObjectSpawn> _canonSpawnTransforms;
    private List<GameObject> _createdObjects = new List<GameObject>();
    
    public float _horizontalJitter = 0.1f;

    public int ObjectProduced;

    private int _canonCraftStage;

    private void Start()
    {
        ObjectProduced = 0;
        _canonCraftStage = 0;
        SceneTransition.Instance.OnTransitionOnGoing += ClearCreatedObjects;
    }

    private void ClearCreatedObjects()
    {
        ObjectProduced = 0;
        for (int i = 0; i < _createdObjects.Count; i++)
        {
            Destroy(_createdObjects[i]);
        }
        _createdObjects.Clear();
    }

    public void CraftObject()
    {
        switch (GameManager.Instance.CurrentGameAct)
        {
            case GameManager.EnumGameAct.Act1:
                AddWheel();
                break;
            case GameManager.EnumGameAct.Act2:
                AddWhistle();
                break;
            case GameManager.EnumGameAct.Act3:
                AddCanon();
                break;
        }
    }

    private void AddWheel()
    {
        Vector3 spawnPos = _wheelSpawnTransform.position;

        if (_createdObjects.Count != 0)
        {
            Transform lastWheel = _createdObjects[_createdObjects.Count - 1].transform;

            spawnPos = lastWheel.position + new Vector3(0, 0.08f, 0);

            spawnPos.x += Random.Range(-_horizontalJitter, _horizontalJitter);
            spawnPos.z += Random.Range(-_horizontalJitter, _horizontalJitter);
        }

        GameObject wheel = Instantiate(_objectsToCraft.Find(e => e.GameAct == GameManager.Instance.CurrentGameAct).ObjectToCraft, spawnPos, Quaternion.identity);
        ParticleSystem ps = wheel.GetComponentInChildren<ParticleSystem>();
        ps.Play();
        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        wheel.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        _createdObjects.Add(wheel);
        ObjectProduced += 1;
    }

    private void AddWhistle()
    {
        for (int i = 0; i < _whistleSpawnTransforms.Count; i++)
        {
            if (!_whistleSpawnTransforms[i].isTaken)
            {
                WhistleObjectSpawn whistleObjectStruct = _whistleSpawnTransforms[i];
                GameObject prefab = _objectsToCraft.Find(e => e.GameAct == GameManager.Instance.CurrentGameAct).ObjectToCraft;
                GameObject spawnedWhistle = Instantiate(prefab, whistleObjectStruct.Spawn.position, prefab.transform.rotation);
                
                Vector3 euler = spawnedWhistle.transform.rotation.eulerAngles;
                
                if (Random.value > 0.5f)
                    euler.y = -90f;

                float jitter = 20f;
                euler.y += Random.Range(-jitter, jitter);

                spawnedWhistle.transform.rotation = Quaternion.Euler(euler);
                
                ParticleSystem ps = spawnedWhistle.GetComponentInChildren<ParticleSystem>();
                ps.Play();
                var main = ps.main;
                main.stopAction = ParticleSystemStopAction.Destroy;
                
                _createdObjects.Add(spawnedWhistle);
                ObjectProduced += 1;
                whistleObjectStruct.isTaken = true;
                _whistleSpawnTransforms[i] = whistleObjectStruct;
                break;
            }
        }
    }
    
    private void AddCanon()
    {
        _canonCraftStage++;
        if (_canonCraftStage < 4) return;
        for (int i = 0; i < _canonSpawnTransforms.Count; i++)
        {
            if (!_canonSpawnTransforms[i].isTaken)
            {
                WhistleObjectSpawn canonObjectStruct = _canonSpawnTransforms[i];
                GameObject prefab = _objectsToCraft.Find(e => e.GameAct == GameManager.Instance.CurrentGameAct).ObjectToCraft;
                GameObject spawnedWhistle = Instantiate(prefab, canonObjectStruct.Spawn.position, prefab.transform.rotation);
                
                ParticleSystem ps = spawnedWhistle.GetComponentInChildren<ParticleSystem>();
                ps.Play();
                var main = ps.main;
                main.stopAction = ParticleSystemStopAction.Destroy;
                
                _createdObjects.Add(spawnedWhistle);
                ObjectProduced += 1;
                canonObjectStruct.isTaken = true;
                _canonSpawnTransforms[i] = canonObjectStruct;
                _canonCraftStage = 0;
                break;
            }
        }
    }
}
