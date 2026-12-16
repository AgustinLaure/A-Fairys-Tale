using System;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using static PageTransition;

public class SceneLoader : MonoSingleton<SceneLoader>
{
    [SerializeField] private LoadingScreen loadingScreen;
    [SerializeField] private PageTransitionManager transitionManager;

    public PageTransitionType transitionType = PageTransitionType.OpenBook;

    public Action OnSceneChangeStart;

    private bool isLoading;

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<SceneLoader>(this);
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
            yield return FinishLoading(sceneName, operation, extraLoadTime);

            if (transitionManager != null)
            {
                transitionManager.transitionType = transitionType;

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
                transitionManager.transitionType = transitionType;

                yield return transitionManager.StartTransition(betweenCaptures: FinishLoading(sceneName, operation, extraLoadTime));
            }
            else
            {
                yield return FinishLoading(sceneName,operation, extraLoadTime);
            }
        }

        transitionType = PageTransitionType.NormalPageTurn;
        isLoading = false;
    }

    public void QuitGame(string coverSceneName)
    {
        if (isLoading)
        {
            return;
        }

        transitionType = PageTransitionType.CloseBook;
        StartCoroutine(QuitGameRoutine(coverSceneName));
    }

    private IEnumerator QuitGameRoutine(string coverSceneName)
    {
        yield return LoadSceneAsync(coverSceneName, 0f, false);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FinishLoading(string sceneName, AsyncOperation operation, float extraLoadTime)
    {
        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }

        ServiceLocator.Instance.GetService<EventBus>().Raise<OnSceneLoaded>(sceneName);

        float remainingTime = extraLoadTime;
        while (remainingTime > 0f)
        {
            remainingTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;
    }
}