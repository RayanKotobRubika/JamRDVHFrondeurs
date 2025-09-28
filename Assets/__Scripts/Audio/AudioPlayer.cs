using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

public class AudioPlayer : MonoBehaviour
{
    [field:SerializeField] public string Name { get; private set; }
    
    public Sound[] SoundList;

    private Dictionary<string, AudioSource> _soundSources = new Dictionary<string, AudioSource>();

    private void Start()
    {
        foreach (Sound sound in SoundList)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            
            source.clip = sound.Clips[Random.Range(0, sound.Clips.Count - 1)];
            source.outputAudioMixerGroup = SoundMixerManager.Instance.GetGroup(sound.Type);
            source.loop = false;
            source.spatialBlend = sound.SpatialBlend;
            source.volume = sound.Volume;
            source.rolloffMode = sound.RolloffMode;
            if (source.minDistance == 0 && source.maxDistance == 0)
            {
                source.minDistance = 1;
                source.maxDistance = 500;
            }
            else
            {
                source.minDistance = sound.MinDistance;
                source.maxDistance = sound.MaxDistance;
            }

            _soundSources[sound.Name] = source;
            Debug.Log("Sound Name : "+sound.Name+" in the "+Name);

            if (!sound.PlayOnStart) continue;

            if (sound.Loop)
            {
                StartCoroutine(sound.LoopDelay == 0 ? LoopSound(sound, source) : LoopDelayedSound(sound, source));
            }
            else
            {
                StartCoroutine(PlayAfterDelay(sound, source));
            }
        }
    }

    private IEnumerator LoopDelayedSound(Sound sound, AudioSource source)
    {
        yield return new WaitForSeconds(sound.PlayDelay);

        while (true)
        {
            source.clip = sound.Clips[Random.Range(0, sound.Clips.Count)];
            source.Play();
            yield return new WaitForSeconds(sound.LoopDelay);
        }
    }
    
    private IEnumerator LoopSound(Sound sound, AudioSource source)
    {
        yield return new WaitForSeconds(sound.PlayDelay);

        while (true)
        {
            source.clip = sound.Clips[Random.Range(0, sound.Clips.Count)];
            source.Play();
            yield return new WaitForSeconds(source.clip.length);
        }
    }

    public void PlaySound(string name)
    {
        if (!_soundSources.ContainsKey(name))
        {
            Debug.LogWarning($"Sound '{name}' not found!");
            return;
        }

        AudioSource source = _soundSources[name];
        Sound sound = System.Array.Find(SoundList, s => s.Name == name);

        source.clip = sound.Clips[Random.Range(0, sound.Clips.Count - 1)];
        source.Play();
    }
    
    public void StopSound(string name)
    {
        if (!_soundSources.ContainsKey(name))
        {
            Debug.LogWarning($"Sound '{name}' not found!");
            return;
        }

        AudioSource source = _soundSources[name];
        if (source.isPlaying)
        {
            source.Stop();
        }
    }

    private IEnumerator PlayAfterDelay(Sound sound, AudioSource source)
    {
        yield return new WaitForSeconds(sound.PlayDelay);
        source.Play();
    }
}
