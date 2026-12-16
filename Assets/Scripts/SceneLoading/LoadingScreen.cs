using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class LoadingScreen : MonoSingleton<LoadingScreen>
{
    [SerializeField] private GameObject loadingVisualPanel;
    [SerializeField] private TMP_Text progressText;
    public int dotsPerSecond = 9;
    public float extraLoadTime = 0.0f;

    private float startLoadTime = 0.0f;

    public bool IsVisible => loadingVisualPanel != null && loadingVisualPanel.activeSelf;

    protected override void OnAwaken()
    {
        if (loadingVisualPanel != null)
        {
            loadingVisualPanel.SetActive(false);
        }

        ServiceLocator.Instance.AddServiceAsGameObject<LoadingScreen>(this);
    }

    public void Update()
    {
        if (progressText == null) return;

        float loadTime = Time.time - startLoadTime;
        int step = Mathf.FloorToInt(loadTime) % dotsPerSecond;

        string loadText = "Loading";

        for (int i = 0; i < step; i++)
        {
            loadText += ".";
        }

        progressText.text = loadText;
    }

    public void UpdateProgress(float progress)
    {
    }

    public void Show()
    {
        startLoadTime = Time.time;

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