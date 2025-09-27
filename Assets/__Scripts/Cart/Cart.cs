using System.Collections.Generic;
using UnityEngine;

public class Cart : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] private List<Transform> _objectPosition;
    
    private void Start()
    {
        ConvoyerObject.OnCompletion += PutAway;
    }

    private void PutAway(ConvoyerObject convoyerObject)
    {
        int r = Random.Range(0, _objectPosition.Count);
        
        convoyerObject.transform.position = _objectPosition[r].position;
    }
}
