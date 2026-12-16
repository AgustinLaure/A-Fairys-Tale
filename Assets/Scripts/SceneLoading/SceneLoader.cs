using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoSingleton<SceneLoader>
{
    [SerializeField] private LoadingScreen loadingScreen;
    [SerializeField] private PageTransitionManager transitionManager;

    private EventBus eventBus;

    public Action OnSceneChangeStart;

    private bool isLoading;
    public bool zoomOut = true;

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<SceneLoader>(this);

        eventBus = ServiceLocator.Instance.GetService<EventBus>();
    }

    public void LoadScene(string sceneName, float extraLoadTime = 0f, bool useLoadingScreen = true)
    {
        if (isLoading) return;

        if (loadingScreen == null)
        {
            loadingScreen = ServiceLocator.Instance.GetService<LoadingScreen>();
        }

        if (transitionManager == null)
        {
            transitionManager = ServiceLocator.Instance.GetService<PageTransitionManager>();
        }

        StartCoroutine(LoadSceneAsync(sceneName, extraLoadTime, useLoadingScreen));
    }

    private IEnumerator LoadSceneAsync(string sceneName, float extraLoadTime, bool useLoadingScreen)
    {
        isLoading = true;
        OnSceneChangeStart?.Invoke();

        if (useLoadingScreen) loadingScreen?.Show();

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = useLoadingScreen;

        while (operation.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            if (useLoadingScreen) loadingScreen?.UpdateProgress(progress);
            yield return null;
        }

        if (useLoadingScreen)
        {
            loadingScreen?.UpdateProgress(1f);
            yield return FinishLoading(operation, extraLoadTime);

            if (transitionManager != null)
            {
                transitionManager.zoomOut = zoomOut;
                yield return transitionManager.StartTransition(() => loadingScreen?.Hide());
            }
            else
            {
                loadingScreen?.Hide();
            }
        }
        else
        {
            if (transitionManager != null)
            {
                transitionManager.zoomOut = zoomOut;
                yield return transitionManager.StartTransition(betweenCaptures: FinishLoading(operation, extraLoadTime));
            }
            else
            {
                yield return FinishLoading(operation, extraLoadTime);
            }
        }

        zoomOut = false;
        isLoading = false;

        eventBus.Raise<OnSceneLoaded>(sceneName);
    }

    private IEnumerator FinishLoading(AsyncOperation operation, float extraLoadTime)
    {
        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }

        float remainingTime = extraLoadTime;
        while (remainingTime > 0f)
        {
            remainingTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;
    }
}