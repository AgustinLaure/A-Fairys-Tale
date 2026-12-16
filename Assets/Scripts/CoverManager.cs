using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static System.TimeZoneInfo;

public class CoverManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup continueText;

    [SerializeField] private float minContinueAlpha;
    [SerializeField] private float continueAnimationTime;

    private Coroutine continueAnimationCoroutine = null;

    private bool isShowing = true;

    private void Start()
    {
        if (SceneLoader.Instance.transitionType == PageTransition.PageTransitionType.CloseBook)
        {
            UiUtils.SetCanvasActive(continueText, false);
            isShowing = false;
            return;
        }

        ServiceLocator.Instance.GetService<EventBus>().Raise<OnSceneLoaded>("MainMenu");

        continueAnimationCoroutine = StartCoroutine(ContinueAnimationCoroutine());

        if (SceneLoader.Instance.transitionType == PageTransition.PageTransitionType.OpenBook)
        {
            continueText.alpha = 1;
        }
    }
    void Update()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame && isShowing)
        {
            SceneLoader.Instance.LoadScene("MainMenu", 0, false);

            UiUtils.SetCanvasActive(continueText, false);

            if (continueAnimationCoroutine != null)
            {
                StopCoroutine(continueAnimationCoroutine);
            }

            isShowing = false;
        }

        if (isShowing && continueAnimationCoroutine == null)
        {
            continueAnimationCoroutine = StartCoroutine(ContinueAnimationCoroutine());
        }
    }

    private IEnumerator ContinueAnimationCoroutine()
    {
        float t = 1f;

        while (t > minContinueAlpha)
        {
            t -= Time.deltaTime / continueAnimationTime;
            continueText.alpha = t;

            yield return null;
        }

        continueText.alpha = minContinueAlpha;

        t = minContinueAlpha;

        while (t < 1)
        {
            t += Time.deltaTime / continueAnimationTime;
            continueText.alpha = t;

            yield return null;
        }

        continueText.alpha = 1;

        continueAnimationCoroutine = null;
    }
}
