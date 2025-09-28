using System;
using UnityEngine;

[Serializable]
public struct EndScreenTextData
{
    public EndCause Cause;
    public string CauseText;
    public string ContextText;
    public string ExplanationText;
}
