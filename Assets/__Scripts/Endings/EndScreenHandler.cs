using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndScreenHandler : MonoBehaviour
{
    public static EndScreenHandler Instance;

    [SerializeField] private EndScreenData _data;
    
    [SerializeField] private CanvasGroup _screenGroup;
    [SerializeField] private CanvasGroup _contextGroup;
    [SerializeField] private CanvasGroup _explanationGroup;
    [SerializeField] private CanvasGroup _playAgainGroup;
    
    [SerializeField] private float _fadeInTime;
    
    [SerializeField] private TextMeshProUGUI _causeTxt;
    [SerializeField] private TextMeshProUGUI _contextTxt;
    [SerializeField] private TextMeshProUGUI _explanationTxt;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        
        Instance = this;
    }

    public void ShowEndScreen(EndCause cause)
    {
        Debug.Log("ShowEndScreen: "+cause);
        _causeTxt.text = _data.GetData(cause).CauseText;
        _contextTxt.text = _data.GetData(cause).ContextText;
        _explanationTxt.text = _data.GetData(cause).ExplanationText;
        
        StopAllCoroutines();
        StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {

        // Correct order: Screen → Cause → Context → Explanation
        yield return StartCoroutine(FadeIn(_screenGroup));
        yield return StartCoroutine(FadeIn(_contextGroup));
        yield return StartCoroutine(FadeIn(_explanationGroup));
    }

    private IEnumerator FadeIn(CanvasGroup group)
    {
        group.alpha = 0;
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

    private IEnumerator FadeOut(CanvasGroup group, bool disableGO = true)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;

        while (elapsed < _fadeInTime)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, 0, elapsed / _fadeInTime);
            yield return null;
        }

        group.alpha = 0;
        Helpers.DisableCanvaGroup(group);
        if(disableGO)
            group.gameObject.SetActive(false);
    }

    public void ShowPlayAgain()
    {
        StopAllCoroutines();
        StartCoroutine(ShowPlayAgainSequence());
    }

    private IEnumerator ShowPlayAgainSequence()
    {
        yield return StartCoroutine(FadeOut(_explanationGroup));
        yield return StartCoroutine(FadeIn(_playAgainGroup));
    }

    public void HideAll()
    {
        StopAllCoroutines();
        StartCoroutine(HideAllSequence());
    }

    private IEnumerator HideAllSequence()
    {
        AudioManager.Instance.StopSound("Stereo", "Ambient GAME OVER");
        yield return StartCoroutine(FadeOut(_explanationGroup));
        yield return StartCoroutine(FadeOut(_playAgainGroup));
        yield return StartCoroutine(FadeOut(_contextGroup));
        yield return StartCoroutine(FadeOut(_screenGroup, false));
    }
}
