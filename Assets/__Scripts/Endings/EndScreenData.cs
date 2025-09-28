using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "EndScreenData", menuName = "JamRDVHFrondeurs/EndScreenData")]
public class EndScreenData : ScriptableObject
{
    [field:SerializeField] public List<EndScreenTextData> Data { get; private set; }

    public EndScreenTextData GetData(EndCause cause)
    {
        Debug.Log("Cause : "+cause);
        Debug.Log(Data.FirstOrDefault(data => data.Cause == cause).Cause);
        return Data.FirstOrDefault(data => data.Cause == cause);
    }
}
