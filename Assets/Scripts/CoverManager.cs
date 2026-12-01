using UnityEngine;
using UnityEngine.InputSystem;

public class CoverManager : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            SceneLoader.Instance.LoadScene("MainMenu", 0, false);
        }
    }
}
