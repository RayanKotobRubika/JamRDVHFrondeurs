using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private Dictionary<string, AudioPlayer> _players = new Dictionary<string, AudioPlayer>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        RegisterPlayers();
    }

    private void Start()
    {
        PlaySound("Stereo", "Ambient MAIN MENU");
        PlaySound("Music", "MainTitle");
    }

    private void RegisterPlayers()
    {
        _players.Clear();
        AudioPlayer[] players = FindObjectsOfType<AudioPlayer>(true); 
        foreach (var player in players)
        {
            string key = player.Name;
            if (_players.ContainsKey(key))
            {
                Debug.LogWarning($"Duplicate AudioPlayer with name '{key}' found. Ignoring duplicate.");
                continue;
            }
            _players[key] = player;
        }
    }

    public void PlaySound(string playerName, string soundName)
    {
        if (!_players.TryGetValue(playerName, out var player))
        {
            Debug.LogWarning($"AudioPlayer '{playerName}' not found.");
            return;
        }

        player.PlaySound(soundName);
    }
    
    public void StopSound(string playerName, string soundName)
    {
        if (!_players.TryGetValue(playerName, out var player))
        {
            Debug.LogWarning($"AudioPlayer '{playerName}' not found.");
            return;
        }

        player.StopSound(soundName);
    }

}