using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoSingleton<SceneLoader>
{
    [SerializeField] private LoadingScreen loadingScreen;
    [SerializeField] private PageTransitionManager transitionManager;

    public Action OnSceneChangeStart;

    private bool isLoading;

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<SceneLoader>(this);
    }

    public void LoadScene(string sceneName, float extraLoadTime = 0f)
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

        StartCoroutine(LoadSceneAsync(sceneName, extraLoadTime));
    }

    private IEnumerator LoadSceneAsync(string sceneName, float extraLoadTime)
    {
        isLoading = true;
        OnSceneChangeStart?.Invoke();

        loadingScreen?.Show();

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            loadingScreen?.UpdateProgress(progress);
            yield return null;
        }

        loadingScreen?.UpdateProgress(1f);

        float remainingTime = extraLoadTime;
        while (remainingTime > 0f)
        {
            remainingTime -= Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;

        if (transitionManager != null)
        {
            yield return transitionManager.StartTransition(() => loadingScreen?.Hide());
        }
        else
        {
            loadingScreen?.Hide();
        }

        isLoading = false;
    }
}