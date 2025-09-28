using System;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [SerializeField] private float _levelTime = 120;
    public float Timer { get; private set; } = -1;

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
        Timer = _levelTime;
        _slider.value = 1;
    }

    private void Update()
    {
        if (Timer <= 0) return;
        
        Timer -= Time.deltaTime;
        _slider.value = Timer/_levelTime;

        if (Timer <= 30 && !_thirtySecondsTriggered)
        {
            OnThirtySecond?.Invoke();
            _thirtySecondsTriggered = true;
            AudioManager.Instance.PlaySound("CM","30S12");
            AudioManager.Instance.PlaySound("Music","Timer");
        }

        if (Timer > 0) return;
        
        Timer = 0;
        OnTimerEnd?.Invoke();
    }
}
