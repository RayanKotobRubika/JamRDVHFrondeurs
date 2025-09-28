using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class QTEArrows : MonoBehaviour
{
    [SerializeField] private Sprite _qteArrow;
    [SerializeField] private List<Image> _arrowImages;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _validatedColor;
    [SerializeField] private Color _successColor;
    [SerializeField] private Color _errorColor;
    [SerializeField] private float _hideDelay = 0.5f;
    [SerializeField] private Slider _slider;
    private float _qteTime;
    private float _timer;
    private bool _isActive = false;

    private void Start()
    {
        QTEHandler.Instance.OnQTEStart += ShowSequence;
        QTEHandler.Instance.OnQTEFail += ShowFail;
        QTEHandler.Instance.OnQTESuccess += Success;
        QTEHandler.Instance.OnCorrectInput += ValidateArrow;
    }

    private void OnDisable()
    {
        QTEHandler.Instance.OnQTEStart -= ShowSequence;
        QTEHandler.Instance.OnQTEFail -= ShowFail;
        QTEHandler.Instance.OnQTESuccess -= Success;
        QTEHandler.Instance.OnCorrectInput -= ValidateArrow;
    }

    private void Update()
    {
        if (!_isActive) return;
        
        _timer -= Time.deltaTime;
        _slider.value = _timer / _qteTime;
    }

    private void ShowSequence(List<Key> sequence, float time)
    {
        HideAll();
        
        _isActive = true;
        _slider.value = 1;
        _qteTime = time;
        _timer = time;
        _slider.gameObject.SetActive(true);

        for (int i = 0; i < sequence.Count && i < _arrowImages.Count; i++)
        {
            Image img = _arrowImages[i];
            img.gameObject.SetActive(true);
            img.sprite = _qteArrow;
            img.transform.rotation = Quaternion.Euler(0f, 0f, GetRotation(sequence[i]));
            img.color = _defaultColor;
        }
    }

    private void ValidateArrow(int index)
    {
        if (index < 0 || index >= _arrowImages.Count) return;
        _arrowImages[index].color = _validatedColor;
    }

    private void ShowFail()
    {
        _isActive = false;
        
        foreach (Image img in _arrowImages.Where(img => img.gameObject.activeSelf))
        {
            img.color = _errorColor;
        }

        StopAllCoroutines();
        StartCoroutine(RestartAfterDelay());
    }

    private void Success()
    {
        _isActive = false;
        
        foreach (Image img in _arrowImages.Where(img => img.gameObject.activeSelf))
        {
            img.color = _successColor;
        }
        
        StopAllCoroutines();
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(_hideDelay);
        HideAll();
    }
    
    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(_hideDelay);
        HideAll();
        QTEHandler.Instance.RestartQTE();
    }

    private void HideAll()
    {
        _slider.gameObject.SetActive(false);
        
        foreach (Image img in _arrowImages)
        {
            img.gameObject.SetActive(false);
            img.color = _defaultColor;
        }
    }

    private float GetRotation(Key key)
    {
        return key switch
        {
            Key.LeftArrow => 0f,
            Key.UpArrow    => 90f,
            Key.RightArrow  => 180f,
            Key.DownArrow  => 270f,
            _              => 0f
        };
    }
}
