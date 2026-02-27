using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Fade : MonoBehaviour
{
    [SerializeField] private float _fadeSpeed;
    [SerializeField] private bool _fadeIn;
    [SerializeField] private bool _fadeOnStart;

    public UnityEvent OnFadeComplete;

    private void Start()
    {
        if (_fadeOnStart)
        {
            FadeMe();
        }
    }

    public void FadeMe()
    {
        if (_fadeIn)
        {
            StartCoroutine(DoFadeIn());
        }
        else
        {
            StartCoroutine(DoFadeOut());
        }
    }

    IEnumerator DoFadeIn()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        while (canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += Time.deltaTime / _fadeSpeed;
            yield return null;
        }

        OnFadeComplete.Invoke();
        canvasGroup.interactable = true;
        
        yield return null;
    }

    IEnumerator DoFadeOut()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        while (canvasGroup.alpha > 0)
        {
            canvasGroup.alpha -= Time.deltaTime / _fadeSpeed;
            yield return null;
        }
        canvasGroup.interactable = false;
        OnFadeComplete.Invoke();
        yield return null;
    }
}
