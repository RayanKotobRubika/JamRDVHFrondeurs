using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QTEData", menuName = "JamRDVHFrondeurs/QTEData")]
public class QTEData : ScriptableObject
{
    [field:SerializeField] public List<QTELevelData> Data = new List<QTELevelData>();
}
