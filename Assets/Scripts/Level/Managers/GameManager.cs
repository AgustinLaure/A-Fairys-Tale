using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameManager : MonoSingleton<GameManager>
{
    private LevelData activeLevelData;

    private LevelManager activeLevelManager;

    private EventBus eventBus;

    public LevelManager levelManager { get { return activeLevelManager; } }
    public LevelData levelData { get { return activeLevelData; } }

    public bool IsMuted { get; private set; }

    public Action OnSceneChangeStart;

    public LoadingScreen loadingScreen;

    private int maxLevelWon = 0;

    private const string maxLevelWonName = "MaxLevelWon";

    public int GetMaxLevelWon { get { return maxLevelWon; } }

    protected override void OnAwaken()
    {
        ServiceLocator.Instance.AddServiceAsGameObject<GameManager>(this);

        maxLevelWon = PlayerPrefs.GetInt(maxLevelWonName);
    }

    public void AddMaxLevel(int maxLevel)
    {
        if (maxLevel > maxLevelWon)
        {
            maxLevelWon = maxLevel;
        }
    }

    public void SetActiveLevelManager(LevelManager levelManager)
    {
        activeLevelManager = levelManager;
        if (activeLevelManager == null)
        {
            Debug.Log("Level manager is null!");
            return;
        }
        Debug.Log("Added level manager" + activeLevelManager.name);
        Debug.Log("Its a " + (((levelManager is GameplayLevelManager)) ? "Gameplay " : "Folding " + " manager"));
    }

    public void SetActiveLevelData(LevelData levelData)
    {
        activeLevelData = levelData;
        if (activeLevelData != null) Debug.Log("Changed level to " + activeLevelData.levelName);
    }

    public void StartLevel()
    {
        if (activeLevelData == null)
        {
            Debug.LogError("No level set! Cant start");
            return;
        }
        if (activeLevelData.GetLevelType() == LevelType.None)
        {
            Debug.LogError("Level Data is invalid!");
            return;
        }

        Debug.Log("Started level " + activeLevelData.levelName);


        ServiceLocator.Instance.GetService<SceneLoader>().LoadScene(activeLevelData.sceneName, (activeLevelData.GetLevelType() == LevelType.Gameplay) ? GameplayLevelManager.extraLevelLoadTime : 0.7f);
    }

    //public void LoadScene(string name, float loadTime = 0.0f)
    //{
    //    Debug.Log("Load scene: " + name);

    //    loadingScreen.extraLoadTime = loadTime;

    //    StartCoroutine(LoadSceneAsync(name));
    //}

    public void HandleToggleMute()
    {
        IsMuted = !IsMuted;

        if (IsMuted)
        {
            //mute logic
        }
        else
        {
            //unmute logic
        }
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetInt(maxLevelWonName, maxLevelWon);
    }
}
