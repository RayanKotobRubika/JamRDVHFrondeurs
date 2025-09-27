using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class QTEHandler : MonoBehaviour
{
    public static QTEHandler Instance;

    [SerializeField] private int _level;
    [SerializeField] private QTEData _data;

    private QTELevelData _levelData;
    private List<KeyCode> _currentSequence;
    private int _currentIndex;
    private float _timer;
    private bool _isActive;

    public event Action OnQTESuccess;
    public event Action OnQTEFail;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this);
            return;
        }
        
        Instance = this;
        _levelData = _data.Data[_level];
    }

    private void Update()
    {
        if (!_isActive) return;

        _timer -= Time.deltaTime;
        
        if (_timer <= 0f)
        {
            Fail();
            return;
        }

        if (!Input.anyKeyDown) return;
        
        foreach (KeyCode key in _levelData.Keys.Where(key => Input.GetKeyDown(key)))
        {
            CheckInput(key);
            break;
        }
    }

    public void StartQTE()
    {
        _currentSequence = new List<KeyCode>();
        for (int i = 0; i < _levelData.Length; i++)
        {
            KeyCode randomKey = _levelData.Keys[UnityEngine.Random.Range(0, _levelData.Keys.Count)];
            _currentSequence.Add(randomKey);
        }

        _currentIndex = 0;
        _timer = _levelData.TimeLimit;
        _isActive = true;

        Debug.Log("QTE Started! Sequence: " + string.Join(", ", _currentSequence));
    }

    private void CheckInput(KeyCode input)
    {
        if (input == _currentSequence[_currentIndex])
        {
            _currentIndex++;
            Debug.Log("Correct: " + input);

            if (_currentIndex >= _currentSequence.Count) Success();
        }
        else Fail();
    }

    private void Success()
    {
        _isActive = false;
        Debug.Log("QTE Success!");
        OnQTESuccess?.Invoke();
    }

    private void Fail()
    {
        _isActive = false;
        Debug.Log("QTE Failed!");
        OnQTEFail?.Invoke();
    }
}
