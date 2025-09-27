using System;
using UnityEngine;

[Serializable]
public struct Sound
{
    public string Name;
    public AudioClip Clip;
    public SoundType Type;
    public bool Loop;
    public float LoopDelay;
    public float LoopStartDelay;
}