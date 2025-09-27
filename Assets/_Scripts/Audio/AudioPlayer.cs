using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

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
            
            source.clip = sound.Clip;
            source.outputAudioMixerGroup = SoundMixerManager.Instance.GetGroup(sound.Type);
            source.loop = false;

            _soundSources[sound.Name] = source;

            if (sound.Loop)
            {
                StartCoroutine(LoopSound(sound, source));
            }
        }
    }

    private IEnumerator LoopSound(Sound sound, AudioSource source)
    {
        yield return new WaitForSeconds(sound.LoopStartDelay);

        while (true)
        {
            if (!source.isPlaying)
            {
                source.Play();
            }
            yield return new WaitForSeconds(sound.LoopDelay);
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

        source.Play();
    }

    private IEnumerator PlayAfterDelay(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        source.Play();
    }
}
