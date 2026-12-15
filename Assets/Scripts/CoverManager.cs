using UnityEngine;
using UnityEngine.InputSystem;

public class CoverManager : MonoBehaviour
{
    private void Awake()
    {
        ServiceLocator.Instance.GetService<EventBus>().Raise<OnSceneLoaded>("MainMenu");
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            SceneLoader.Instance.LoadScene("MainMenu", 0, false);
        }
    }
}
