using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    FoldManager foldManager;

    public void Start()
    {
        foldManager = (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager;
        if (foldManager != null) foldManager.uiManager = this;
    }

    public void OnDisable()
    {
        foldManager = (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager;
        if (foldManager != null) foldManager.uiManager = null;
    }

    public void OnRetry()
    {
        SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnBack()
    {
        (ServiceLocator.Instance.GetService<GameManager>().levelManager as FoldingLevelManager).foldManager.ResetLastMove();
    }

    public void OnToggleSound()
    {

    }

    public void OnNextLevel()
    {
        ServiceLocator.Instance.GetService<GameManager>().levelManager.GoToNextLevel();
    }

    public void OnExit()
    {
        BootStrapper.OnReset();
        SceneLoader.Instance.LoadScene("MainMenu");
    }
}
