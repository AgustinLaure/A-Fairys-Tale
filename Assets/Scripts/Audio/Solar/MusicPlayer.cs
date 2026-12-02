using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer instance;

    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    [SerializeField] private AK.Wwise.Event music;
    [SerializeField] private AK.Wwise.State MenuState;
    [SerializeField] private AK.Wwise.State FoldState;
    [SerializeField] private AK.Wwise.State PlayState;
    [SerializeField] private AK.Wwise.State WinState;
    [SerializeField] private AK.Wwise.State LoseState;

    private bool levelEnded;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        eventBus = ServiceLocator.Instance.GetService<EventBus>();

        ChangeState(SceneManager.GetActiveScene().name);
        OnRestart();
    }
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        ChangeState(SceneManager.GetActiveScene().name);
        music.Post(gameObject);
    }

    //agregué esto porque noté que no me estaba funcionando bien en el Restart
    private void HandleSceneLoad(OnSceneLoaded data)
    {
        ChangeState(data.sceneName);
    }
    

    private void ChangeState(string sceneName)
    {
        if (sceneName == "MainMenu")
        {
            MenuState.SetValue();
        }
        else if (sceneName.StartsWith("Folding"))
        {
            FoldState.SetValue();
            Debug.Log("Folding");
        }
        else if (sceneName.StartsWith("Level"))
        {
            PlayState.SetValue();
            eventBus.Subscribe<OnWin>((Action)ChangeToWinState);
            eventBus.Subscribe<OnLose>((Action)ChangeToLoseState);
        }
    }
    private void ChangeToWinState()
    {
        if (levelEnded) return;
        levelEnded = true;
        WinState.SetValue();
    }
    private void ChangeToLoseState()
    {
        if (levelEnded) return;
        levelEnded = true;
        LoseState.SetValue();
    }

    public void OnRestart()
    {
        //esto quiza es redundante
        ChangeState(SceneManager.GetActiveScene().name);
        eventBus.Subscribe<OnSceneLoaded>((Action<OnSceneLoaded>)HandleSceneLoad);
    }

    private void OnDestroy()
    {

    }
}
