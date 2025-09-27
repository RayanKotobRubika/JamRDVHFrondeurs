using System;
using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
   public static SoundMixerManager Instance;
   
   [field:SerializeField] public AudioMixer Mixer { get; private set; }

   private void Awake()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(this);
         return;
      }

      Instance = this;
   }
   
   public AudioMixerGroup GetGroup(SoundType type)
   {
      string groupName = type switch
      {
         SoundType.Music => "Music",
         SoundType.SFX => "SFX",
         SoundType.Ambience => "Ambient",
         _ => "Master"
      };

      AudioMixerGroup[] groups = Mixer.FindMatchingGroups(groupName);
      if (groups.Length > 0)
         return groups[0];

      Debug.LogWarning($"Mixer group '{groupName}' not found. Falling back to Master.");
      return Mixer.FindMatchingGroups("Master")[0];
   }

   public void SetMasterVolume(float volume)
   {
      Mixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20f);
   }
   
   public void SetMusicVolume(float volume)
   {
      Mixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20f);
   }
   
   public void SetSFXVolume(float volume)
   {
      Mixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20f);
   }
   
   public void SetAmbientVolume(float volume)
   {
      Mixer.SetFloat("AmbientVolume", Mathf.Log10(volume) * 20f);
   }
}
