using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public struct QTELevelData 
{
    public List<Key> Keys;
    public float TimeLimit;
    public int Length;
    public int RequiredQTECount;
}
