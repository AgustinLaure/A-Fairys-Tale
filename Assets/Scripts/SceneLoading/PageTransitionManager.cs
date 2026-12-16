using System;
using System.Collections;
using UnityEngine;
using static PageTransition;

public class PageTransitionManager : MonoSingleton<PageTransitionManager>
{
    [SerializeField] private PageTransition pageTransitionPrefab;

    public event Action OnTransitionStart;
    public event Action OnTransitionEnd;

    public PageTransitionType transitionType = PageTransitionType.OpenBook;

    public bool IsTransitioning { get; private set; }

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<PageTransitionManager>(this);
    }

    public Coroutine StartTransition(Action onFirstPageReady = null, IEnumerator betweenCaptures = null)
    {
        if (IsTransitioning || pageTransitionPrefab == null)
        {
            if (pageTransitionPrefab == null)
            {
                Debug.LogError("[PageTransitionManager] PageTransition prefab is not assigned.", this);
            }

            onFirstPageReady?.Invoke();
            return betweenCaptures != null ? StartCoroutine(betweenCaptures) : null;
        }

        return StartCoroutine(TransitionRoutine(onFirstPageReady, betweenCaptures, transitionType));
    }

    private IEnumerator TransitionRoutine(Action onFirstPageReady, IEnumerator betweenCaptures, PageTransitionType activeType)
    {
        IsTransitioning = true;
        OnTransitionStart?.Invoke();

        PageTransition activeTransition = Instantiate(pageTransitionPrefab, transform);
        activeTransition.transitionType = activeType;

        yield return activeTransition.CaptureFirstPage();
        activeTransition.BeginSwap(null);
        onFirstPageReady?.Invoke();

        if (betweenCaptures != null)
        {
            yield return StartCoroutine(betweenCaptures);
        }

        Camera sceneCamera = FindActiveSceneCamera(activeTransition.TransitionCamera);
        activeTransition.CaptureSecondPage(sceneCamera);
        activeTransition.BeginSwap(sceneCamera);

        yield return activeTransition.PlayTransition();

        if (activeType != PageTransitionType.CloseBook)
        {
            activeTransition.EndSwap(sceneCamera);
            Destroy(activeTransition.gameObject);
        }

        IsTransitioning = false;
        OnTransitionEnd?.Invoke();
    }

    private Camera FindActiveSceneCamera(Camera transitionCamera)
    {
        if (Camera.main != null && Camera.main != transitionCamera)
        {
            return Camera.main;
        }

        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (cam.isActiveAndEnabled && cam != transitionCamera)
            {
                return cam;
            }
        }

        return null;
    }
}