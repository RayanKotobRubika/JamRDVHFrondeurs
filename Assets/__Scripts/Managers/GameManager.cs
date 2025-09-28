using System;
using Unity.Cinemachine;
using UnityEditor.Analytics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[DefaultExecutionOrder(-10)]
public class GameManager : Singleton<GameManager>
{

    public enum EnumGameAct
    {
        Act1 = 1,
        Act2 = 2,
        Act3 = 3
    }
    
    private bool _gamePaused = false;
    public Action OnLost;
    
    [SerializeField] private int _maxStackThreshold = 6;
    public int CurrentObjectCount { get; set; } = 0;
    
    [SerializeField] private CanvasGroup _pauseMenu;
    [SerializeField] private CanvasGroup _inGameUI;
    [SerializeField] private CanvasGroup _mainmenu;
    [SerializeField] private PlayerController _playerController;

    public CinemachineCamera MainMenuCamera;
    
    private EnumGameAct _currentGameAct = EnumGameAct.Act1;
    
    [FormerlySerializedAs("CreateWheel")] public CreateObject createObject;
    
    public EnumGameAct CurrentGameAct { get => _currentGameAct; set => _currentGameAct = value; }
    
    private InputManager _inputManager;

    public Action<EnumGameAct> OnGameLevelChanged;

    private EnumGameAct targetGameAct;

    private void Start()
    {
        //_currentGameAct = EnumGameAct.Act2;
        _currentGameAct = EnumGameAct.Act1;
        _inputManager = InputManager.Instance;
        _inputManager.DisableController();
        _inputManager.OnPause += TogglePause;
        TimeManager.Instance.OnTimerEnd += EndGame;

        SceneTransition.Instance.OnTransitionBegin += HideInGameUI;
        SceneTransition.Instance.OnTransitionOnGoing += RefreshScene;
        SceneTransition.Instance.OnTransitionEnd += ActiveInGameUI;
        
        AudioManager.Instance.PlaySound("Stereo", "Ambient MAIN MENU");

        //StartActOne();
        //GoToNextAct(EnumGameAct.Act3);
    }

    private void OnDisable()
    {
        _inputManager.OnPause -= TogglePause;
        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.OnTransitionBegin -= HideInGameUI;
            SceneTransition.Instance.OnTransitionOnGoing -= RefreshScene;
            SceneTransition.Instance.OnTransitionEnd -= ActiveInGameUI;
        }
    }

    private void Update()
    {
        if (CurrentObjectCount <= _maxStackThreshold) return;
        
        CurrentObjectCount = 0;
        ToggleCursor(true);
        GameOver(EndCause.SlowWork);
    }

    private void RefreshScene()
    {
        QTEHandler.Instance.SuccessCount = 0;
        SwitchToAct(targetGameAct);
    }

    public void StartActOne()
    {
        EndScreenHandler.Instance.HideAll();
        targetGameAct = EnumGameAct.Act1;
        StartCoroutine(SceneTransition.Instance.BeginTransition(true));
    }

    public void GoToNextAct()
    {
        Debug.Log("aaa");
        targetGameAct = _currentGameAct + 1;
        StartCoroutine(SceneTransition.Instance.BeginTransition());
    }

    public void RestartCurrentAct()
    {
        targetGameAct = _currentGameAct;
        StartCoroutine(SceneTransition.Instance.BeginTransition(true));
    }

    private void TogglePause()
    {
        _gamePaused = !_gamePaused;

        if (_gamePaused == true)
        {
            Helpers.DisableCanvaGroup(_inGameUI);
            _inputManager.DisableController();
            ToggleCursor(true);
            Helpers.EnableCanvaGroup(_pauseMenu);
        }
        else
        {
            Helpers.EnableCanvaGroup(_inGameUI);
            ToggleCursor(false);
            Helpers.DisableCanvaGroup(_pauseMenu);
            _inputManager.EnableController();
        }
    }

    public void ToggleCursor(bool enableCursor)
    {
        if (enableCursor)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void EndGame()
    {
        _inputManager.DisableController();
        ToggleCursor(true);
        
        if (QTEHandler.Instance.IsWin)
            VoteScreenHandler.Instance.PromptVote();
        else
            GameOver(EndCause.LowQteCount);
    }

    private void PromptVote()
    {
        Debug.Log("Prompt Vote");
    }

    public void GameOver(EndCause endCause)
    {
        OnLost?.Invoke();
        Debug.Log("_eçrehfgu_erhfgyu_erhfgu_");
        Debug.Log("GameOver: "+endCause);
        EndScreenHandler.Instance.ShowEndScreen(endCause);
    }

    public PlayerController GetPlayerController()
    {
        return _playerController;
    }

    public void SwitchToAct(EnumGameAct gameAct)
    {
        _currentGameAct = gameAct;
        QTEHandler.Instance.Level = (int)_currentGameAct - 1;
        OnGameLevelChanged?.Invoke(_currentGameAct);
    }

    public void HideInGameUI()
    {
        Helpers.DisableCanvaGroup(_inGameUI);
    }

    public void ActiveInGameUI()
    {
        Helpers.EnableCanvaGroup(_inGameUI);
        ToggleCursor(false);
    }

    public void DisableMainMenu()
    {
        AudioManager.Instance.StopSound("Stereo", "Ambient MAIN MENU");
        Helpers.DisableCanvaGroup(_mainmenu);
    }

    public void ShowMainMenu()
    {
        Helpers.EnableCanvaGroup(_mainmenu);
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
