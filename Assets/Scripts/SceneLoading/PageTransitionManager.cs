using System;
using System.Collections;
using UnityEngine;

public class PageTransitionManager : MonoSingleton<PageTransitionManager>
{
    [SerializeField] private PageTransition pageTransitionPrefab;

    public event Action OnTransitionStart;
    public event Action OnTransitionEnd;

    public bool IsTransitioning { get; private set; }

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<PageTransitionManager>(this);
    }

    public Coroutine StartTransition(Action onFirstPageReady = null)
    {
        if (IsTransitioning || pageTransitionPrefab == null)
        {
            if (pageTransitionPrefab == null)
                Debug.LogError($"PageTransition prefab is not assigned on '{gameObject.name}'.", this);
            onFirstPageReady?.Invoke();
            return null;
        }

        return StartCoroutine(TransitionRoutine(onFirstPageReady));
    }

    private IEnumerator TransitionRoutine(Action onFirstPageReady)
    {
        IsTransitioning = true;
        OnTransitionStart?.Invoke();

        PageTransition activeTransition = Instantiate(pageTransitionPrefab, transform);
        Camera sceneCamera = FindActiveSceneCamera(activeTransition.TransitionCamera);

        yield return activeTransition.CaptureFirstPage();
        activeTransition.CaptureSecondPage(sceneCamera);

        activeTransition.BeginSwap(sceneCamera);
        onFirstPageReady?.Invoke();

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