using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    FoldManager foldManager;

    bool isInputActive = true;
    public float nextLevelTransitionTime = 1.5f;

    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject nextButtonHolder;

    public void Start()
    {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
        nextButton.SetActive(false);  
        nextButtonHolder.SetActive(false);  
#endif
    }

    public void OnEnable()
    {
        isInputActive = true;
        foldManager = (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager;
        if (foldManager != null) foldManager.uiManager = this;
    }

    public void OnDisable()
    {
        isInputActive = true;
        foldManager = (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager;
        if (foldManager != null) foldManager.uiManager = null;
    }

    public void OnRetry()
    {
        if(!isInputActive) return;
        SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnBack()
    {
        if(!isInputActive) return;
        (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager.ResetLastMove();
    }

    public void OnToggleSound()
    {

    }

    public void OnNextLevel()
    {
        Debug.Log("OnNextLevel Called");
        if (!isInputActive) return;
        StartCoroutine(NextLevelTransitionCoroutine());
    }

    IEnumerator NextLevelTransitionCoroutine()
    {
        isInputActive = false;

        float transitionTime = 0.0f;

        while (transitionTime < nextLevelTransitionTime)
        {
            transitionTime += Time.deltaTime;
            yield return null;
        }

        ServiceLocator.Instance.GetService<GameManager>().levelManager.GoToNextLevel();
    }

    public void OnExit()
    {
        if(!isInputActive) return;
        BootStrapper.OnReset();
        SceneLoader.Instance.LoadScene("MainMenu");
    }
}
