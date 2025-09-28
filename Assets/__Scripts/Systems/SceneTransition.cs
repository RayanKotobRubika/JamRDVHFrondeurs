using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransition : Singleton<SceneTransition>
{
    
    [Header("Settings")]
    [SerializeField] private float _blackScreenFadeInTime = 2.5f;
    [SerializeField] private float _blackScreenFadeOutTime = 2.5f;
    [SerializeField] private float _textFadeInTime = 1f;
    [SerializeField] private float _textFadeOutTime = 1f;
    
    [Header("References")]
    [SerializeField] private Image _blackScreenImage;
    [SerializeField] private TMP_Text _blackScreenText;
    
    public Action OnTransitionBegin;
    public Action OnTransitionOnGoing;
    public Action OnTransitionEnd;
    
    private Color _blackScreenColor;
    private float _blackScreenAlpha;
    
    private Color _textColor;
    private float _textAlpha;

    private void OnEnable()
    {
        _blackScreenColor = _blackScreenImage.color;
        _blackScreenAlpha = _blackScreenColor.a;
        
        _textColor = _blackScreenText.color;
        _textAlpha = _textColor.a;
    }

    private void UpdateActText(bool restart)
    {
        if(restart)
            _blackScreenText.text = "Act " + ((int)GameManager.Instance.CurrentGameAct) + " - " + GetYear();
        else
            _blackScreenText.text = "Act " + ((int)GameManager.Instance.CurrentGameAct + 1);
    }

    private string GetYear()
    {
        switch ((int)GameManager.Instance.CurrentGameAct)
        {
            case 1:
                return "1837";
            case 2:
                return "1840";
            case 3:
                return "1870";
        }

        return "1840";
    }

    public IEnumerator BeginTransition(bool restart = false)
    {
        InputManager.Instance.DisableEverything();
        
        OnTransitionBegin?.Invoke();
        UpdateActText(restart);

        yield return StartCoroutine(FadeInBlackScreen());
        OnTransitionOnGoing?.Invoke();
        AudioManager.Instance.PlaySound("Stereo", "Ambient Acte "+(int)GameManager.Instance.CurrentGameAct);
        AudioManager.Instance.StopSound("Music", "MainTitle");
        yield return StartCoroutine(FadeOutBlackScreen());
        
        InputManager.Instance.EnableEverything();
        OnTransitionEnd?.Invoke();
    }

    public IEnumerator FadeInBlackScreen()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < _blackScreenFadeInTime)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / _blackScreenFadeInTime);
            _blackScreenAlpha = Mathf.Lerp(0, 1, t);
            _blackScreenColor.a = _blackScreenAlpha;
            _blackScreenImage.color = _blackScreenColor;
            yield return null;
        }

        elapsedTime = 0f;
        _blackScreenAlpha = 1;
        _blackScreenColor.a = _blackScreenAlpha;
        _blackScreenImage.color = _blackScreenColor;
        
        yield return new WaitForSeconds(0.5f);
        
        while (elapsedTime < _textFadeInTime)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / _textFadeInTime);
            _textAlpha = Mathf.Lerp(0, 1, t);
            _textColor.a = _textAlpha;
            _blackScreenText.color = _textColor;
            yield return null;
        }

        _textAlpha = 1;
        _textColor.a = _textAlpha;
        _blackScreenText.color = _textColor;
        
        yield return new WaitForSeconds(2f);
        StartCoroutine(FadeOutBlackScreen());
    }

    public IEnumerator FadeOutBlackScreen()
    {
        float elapsedTime = 0f;
        
        while (elapsedTime < _textFadeOutTime)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / _textFadeOutTime);
            _textAlpha = Mathf.Lerp(1, 0, t);
            _textColor.a = _textAlpha;
            _blackScreenText.color = _textColor;
            yield return null;
        }

        elapsedTime = 0f;
        _textAlpha = 0;
        _textColor.a = _textAlpha;
        _blackScreenText.color = _textColor;
        
        yield return new WaitForSeconds(0.5f);
        
        while (elapsedTime < _blackScreenFadeOutTime)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / _blackScreenFadeOutTime);
            _blackScreenAlpha = Mathf.Lerp(1, 0, t);
            _blackScreenColor.a = _blackScreenAlpha;
            _blackScreenImage.color = _blackScreenColor;
            yield return null;
        }

        _blackScreenAlpha = 0;
        _blackScreenColor.a = _blackScreenAlpha;
        _blackScreenImage.color = _blackScreenColor;
    }
}
