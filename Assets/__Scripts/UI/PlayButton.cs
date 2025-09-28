using UnityEngine;

public class PlayButton : MonoBehaviour
{

    private void Start()
    {
        SceneTransition.Instance.OnTransitionOnGoing += GoToPlayerView;
    }

    private void OnDisable()
    {
        if(SceneTransition.Instance != null)
            SceneTransition.Instance.OnTransitionOnGoing += GoToPlayerView;
    }

    private void GoToPlayerView()
    {
        GameManager.Instance.MainMenuCamera.Priority = 0;
    }

    public void onClick()
    {
        AudioManager.Instance.StopSound("Stereo", "Ambient MAIN MENU");
        GameManager.Instance.StartActOne();
        GameManager.Instance.ToggleCursor(true);
        GameManager.Instance.DisableMainMenu();
    }
}
