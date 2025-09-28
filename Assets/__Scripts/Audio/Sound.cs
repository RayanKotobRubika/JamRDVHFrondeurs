using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Sound
{
    public string Name;
    public List<AudioClip> Clips;
    public SoundType Type;
    public bool PlayOnStart;
    public float PlayDelay;
    public bool Loop;
    public float LoopDelay;
    [Range(0f, 1f)] public float SpatialBlend;
    [Range(0f, 1f)] public float Volume;
    public AudioRolloffMode RolloffMode;
    public float MinDistance;
    public float MaxDistance;
}