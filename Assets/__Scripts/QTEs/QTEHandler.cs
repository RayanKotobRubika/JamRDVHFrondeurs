using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[DefaultExecutionOrder(-1)]
public class QTEHandler : MonoBehaviour
{
    public static QTEHandler Instance;

    [SerializeField] private int _level;
    [SerializeField] private QTEData _data;

    private QTELevelData _levelData;
    private List<Key> _currentSequence;
    private int _currentIndex;
    public float Timer { get; private set; }
    private bool _isActive;

    private InputMap _controls;

    public int SuccessCount { get; set; } = 0;
    public bool IsWin => SuccessCount >= _levelData.RequiredQTECount;
    
    public int Level { get => _level; set => _level = value; }

    public event Action<List<Key>, float> OnQTEStart;
    public event Action<int> OnCorrectInput;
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

        _controls = new InputMap();
        _controls.Enable();
        _controls.QTE.ArrowKey.performed += OnKeyPressed;
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();

    private void Update()
    {
        if (!_isActive) return;

        Timer -= Time.deltaTime;
        if (Timer <= 0f)
            Fail();
    }

    public void StartQTE()
    {
        _levelData = _data.Data[_level];
        
        if (_isActive)
        {
            Fail();
        }
        
        _currentSequence = new List<Key>();
        for (int i = 0; i < _levelData.Length; i++)
        {
            Key randomKey = _levelData.Keys[UnityEngine.Random.Range(0, _levelData.Keys.Count)];
            _currentSequence.Add(randomKey);
        }

        _currentIndex = 0;
        Timer = _levelData.TimeLimit;
        _isActive = true;
        
        OnQTEStart?.Invoke(_currentSequence, _levelData.TimeLimit);
    }

    public void RestartQTE()
    {
        _levelData = _data.Data[_level];
        
        _currentSequence = new List<Key>();
        for (int i = 0; i < _levelData.Length; i++)
        {
            Key randomKey = _levelData.Keys[UnityEngine.Random.Range(0, _levelData.Keys.Count)];
            _currentSequence.Add(randomKey);
        }

        _currentIndex = 0;
        Timer = _levelData.TimeLimit;
        _isActive = true;
        
        OnQTEStart?.Invoke(_currentSequence, _levelData.TimeLimit);
    }


    private void OnKeyPressed(InputAction.CallbackContext ctx)
    {
        if (!_isActive) return;
        
        if (_currentIndex < 0 || _currentIndex >= _currentSequence.Count) return;
        
        if (ctx.control is not KeyControl keyControl) return;
        
        Key pressedKey = keyControl.keyCode;

        if (pressedKey == _currentSequence[_currentIndex])
        {
            OnCorrectInput?.Invoke(_currentIndex);
            _currentIndex++;

            if (_currentIndex >= _currentSequence.Count)
                Success();
            else
                AudioManager.Instance.PlaySound("Player", "QTEAction");
            
        }
        else
        {
            Fail();
        }
    }

    private void Success()
    {
        AudioManager.Instance.PlaySound("Player", "QTESuccess");
        AudioManager.Instance.PlaySound("Player", "QTEEnd");
        SuccessCount++;
        _isActive = false;
        OnQTESuccess?.Invoke();
    }

    private void Fail()
    {
        _isActive = false;
        AudioManager.Instance.PlaySound("Player", "QTEFail");
        AudioManager.Instance.PlaySound("Player", "QTEEnd");
        OnQTEFail?.Invoke();
    }
    
    public void CancelQTE()
    {
        if (!_isActive) return;

        _isActive = false;
        _currentSequence = null;
        _currentIndex = 0;
        Timer = 0;

        AudioManager.Instance.PlaySound("Player", "QTEEnd");

        OnQTEFail?.Invoke(); // so UI/other systems clean up properly
    }

}
