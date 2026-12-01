using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class LoadingScreen : MonoSingleton<LoadingScreen>
{
    [SerializeField] private GameObject loadingVisualPanel;
    [SerializeField] private Slider progressBar;
    public float extraLoadTime = 0.0f;


    public event Action<float> OnProgressUpdated;

    public bool IsVisible => loadingVisualPanel != null && loadingVisualPanel.activeSelf;

    protected override void OnAwaken()
    {
        if (loadingVisualPanel != null)
        {
            loadingVisualPanel.SetActive(false);
        }

        ServiceLocator.Instance.AddServiceAsGameObject<LoadingScreen>(this);
    }

    public void UpdateProgress(float progress)
    {
        float clamped = Mathf.Clamp01(progress);

        if (progressBar != null)
        {
            progressBar.value = clamped;
        }

        OnProgressUpdated?.Invoke(clamped);
    }

    public void Show()
    {
        UpdateProgress(0f);

        if (loadingVisualPanel != null)
        {
            loadingVisualPanel.SetActive(true);
        }
    }

    public void Hide()
    {
        if (loadingVisualPanel != null)
        {
            loadingVisualPanel.SetActive(false);
        }
    }

    IEnumerator WaitForLoading()
    {
        Debug.Log("Extra load time of: " + extraLoadTime);

        float loadTime = extraLoadTime;

        while(loadTime > 0.0f)
        {
            loadTime -= Time.deltaTime;
            yield return null;
        }

        Debug.Log("Extra load time reset");
        extraLoadTime = 0.0f;

        yield return null;
    }
}