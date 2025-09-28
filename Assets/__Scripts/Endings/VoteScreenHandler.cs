using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoteScreenHandler : MonoBehaviour
{
    public static VoteScreenHandler Instance;

    [SerializeField] private float _fadeInTime;

    [Serializable]
    private class ScreenSet
    {
        public CanvasGroup screenGroup;
        public CanvasGroup contextGroup;
        public CanvasGroup instructionsGroup;
        public CanvasGroup optionsGroup;

        public IEnumerable<CanvasGroup> Groups
        {
            get
            {
                yield return screenGroup;
                yield return contextGroup;
                yield return instructionsGroup;
                yield return optionsGroup;
            }
        }
    }

    [SerializeField] private ScreenSet[] _screenSets;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    public void PromptVote()
    {
        int index = (int)GameManager.Instance.CurrentGameAct - 1;
        if (index < 0 || index >= _screenSets.Length)
            return;

        StopAllCoroutines();
        StartCoroutine(FadeSequence(_screenSets[index]));
    }

    private IEnumerator FadeSequence(ScreenSet set)
    {
        foreach (var group in set.Groups)
            yield return StartCoroutine(FadeIn(group));
    }

    private IEnumerator FadeIn(CanvasGroup group)
    {
        group.alpha = 0f;
        group.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < _fadeInTime)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Clamp01(elapsed / _fadeInTime);
            yield return null;
        }

        Helpers.EnableCanvaGroup(group);
    }

    private IEnumerator FadeOut(CanvasGroup group)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < _fadeInTime)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / _fadeInTime);
            yield return null;
        }

        group.alpha = 0f;
        Helpers.DisableCanvaGroup(group);
        group.gameObject.SetActive(false);
    }

    public void HideAll()
    {
        StopAllCoroutines();
        StartCoroutine(HideAllSequence());
    }

    private IEnumerator HideAllSequence()
    {
        foreach (var set in _screenSets)
        {
            foreach (var group in set.Groups)
                yield return StartCoroutine(FadeOut(group));
        }
    }

    public void RightVote()
    {
        HideAll();
        GameManager.Instance.GoToNextAct();
    }

    public void WrongVote()
    {
        HideAll();
        GameManager.Instance.GameOver(EndCause.WrongVote);
    }
    
    public void Protest()
    {
        HideAll();
        GameManager.Instance.GameOver(EndCause.Protest);
    }

    public void Exhaustion()
    {
        HideAll();
        GameManager.Instance.GameOver(EndCause.Burnout);
    }

    public void Abandon()
    {
        HideAll();
        GameManager.Instance.GameOver(EndCause.Abandon);
    }
}
