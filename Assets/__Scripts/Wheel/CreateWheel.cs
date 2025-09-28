using System.Collections.Generic;
using UnityEngine;

public class CreateWheel : MonoBehaviour
{
    public GameObject _wheelPrefab;
    public Transform _initialSpawnTransform;
    private List<GameObject> _wheels = new List<GameObject>();
    
    public float _horizontalJitter = 0.1f;

    public void AddWheel()
    {
        Vector3 spawnPos = _initialSpawnTransform.position;

        if (_wheels.Count != 0)
        {
            Transform lastWheel = _wheels[_wheels.Count - 1].transform;

            spawnPos = lastWheel.position + new Vector3(0, 0.08f, 0);

            spawnPos.x += Random.Range(-_horizontalJitter, _horizontalJitter);
            spawnPos.z += Random.Range(-_horizontalJitter, _horizontalJitter);
        }

        GameObject newWheel = Instantiate(_wheelPrefab, spawnPos, Quaternion.identity);
        ParticleSystem ps = newWheel.GetComponentInChildren<ParticleSystem>();
        ps.Play();
        var main = ps.main;
        main.stopAction = ParticleSystemStopAction.Destroy;
        newWheel.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        _wheels.Add(newWheel);
    }
}
