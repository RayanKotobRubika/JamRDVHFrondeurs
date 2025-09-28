using System;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{

    public enum EnumGameAct
    {
        Act1,
        Act2,
        Act3
    }
    
    private bool _gamePaused = false;
    
    [SerializeField] private CanvasGroup _pauseMenu;
    [SerializeField] private CanvasGroup _inGameUI;
    [SerializeField] private PlayerController _playerController;
    
    public CreateWheel CreateWheel;
    public EnumGameAct CurrentGameAct = EnumGameAct.Act1;
    
    private InputManager _inputManager;

    public Action<EnumGameAct> OnGameLevelChanged;

    private void Start()
    {
        _inputManager = InputManager.Instance;
        _inputManager.OnPause += TogglePause;

        SceneTransition.Instance.OnTransitionOnGoing += TestLevelSwitch;
        StartCoroutine(SceneTransition.Instance.BeginTransition());
    }

    private void OnDisable()
    {
        _inputManager.OnPause -= TogglePause;
        SceneTransition.Instance.OnTransitionOnGoing -= TestLevelSwitch;
    }

    private void TestLevelSwitch()
    {
        SwitchToAct(EnumGameAct.Act2);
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

    public PlayerController GetPlayerController()
    {
        return _playerController;
    }

    public void SwitchToAct(EnumGameAct gameAct)
    {
        CurrentGameAct = gameAct;
        OnGameLevelChanged?.Invoke(CurrentGameAct);
    }
}
