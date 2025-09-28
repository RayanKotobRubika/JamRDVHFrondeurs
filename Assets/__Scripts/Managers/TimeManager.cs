using System;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [SerializeField] private float _levelTime = 120;
    private float _timer = -1;

    [SerializeField] private Slider _slider;

    public event Action OnThirtySecond;
    private bool _thirtySecondsTriggered = false;
    public event Action OnTimerEnd;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        
        Instance = this;
    }

    private void Start()
    {
        SceneTransition.Instance.OnTransitionEnd += StartTimer;
    }

    private void OnDisable()
    {
        if(SceneTransition.Instance != null)
            SceneTransition.Instance.OnTransitionEnd -= StartTimer;
    }

    private void StartTimer()
    {
        _timer = _levelTime;
        _slider.value = 1;
    }

    private void Update()
    {
        if (_timer <= 0) return;
        
        _timer -= Time.deltaTime;
        _slider.value = _timer/_levelTime;

        if (_timer <= 30 && !_thirtySecondsTriggered)
        {
            OnThirtySecond?.Invoke();
            _thirtySecondsTriggered = true;
        }

        if (_timer > 0) return;
        
        _timer = 0;
        OnTimerEnd?.Invoke();
    }
}
