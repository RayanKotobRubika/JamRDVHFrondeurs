using System;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private bool _gamePaused = false;

    [Header("Test")]
    [SerializeField] private CanvasGroup _pauseMenu;
    
    private InputManager _inputManager;

    private void Start()
    {
        _inputManager = InputManager.Instance;
        _inputManager.OnPause += TogglePause;
    }

    private void OnDisable()
    {
        _inputManager.OnPause -= TogglePause;
    }

    private void TogglePause()
    {
        print("Game Paused");
        _gamePaused = !_gamePaused;

        if (_gamePaused == true)
        {
            _inputManager.DisableController();
            ToggleCursor(true);
            Helpers.EnableCanvaGroup(_pauseMenu);
        }
        else
        {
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
}
