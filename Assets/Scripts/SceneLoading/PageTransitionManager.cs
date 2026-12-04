using System;
using System.Collections;
using UnityEngine;

public class PageTransitionManager : MonoSingleton<PageTransitionManager>
{
    [SerializeField] private PageTransition pageTransitionPrefab;

    public event Action OnTransitionStart;
    public event Action OnTransitionEnd;

    public bool zoomOut = true;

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

        pageTransitionPrefab.zoomOut = zoomOut;
        return StartCoroutine(TransitionRoutine(onFirstPageReady, betweenCaptures));
    }

    private IEnumerator TransitionRoutine(Action onFirstPageReady, IEnumerator betweenCaptures)
    {
        IsTransitioning = true;
        OnTransitionStart?.Invoke();

        PageTransition activeTransition = Instantiate(pageTransitionPrefab, transform);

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

        activeTransition.EndSwap(sceneCamera);
        Destroy(activeTransition.gameObject);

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