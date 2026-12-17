using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MuteAudio : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private AK.Wwise.State muteState;
    [SerializeField] private AK.Wwise.State unmuteState;
    private GameManager gameManager;

    private void Awake()
    {
        button.onClick.AddListener(HandleClick);
    }

    private void Start()
    {
        gameManager = ServiceLocator.Instance.GetService<GameManager>();
        ApplyState();
    }

    private void HandleClick()
    {
        StartCoroutine(ApplyNextFrame());
    }

    private IEnumerator ApplyNextFrame()
    {
        yield return null;
        ApplyState();
    }

    private void ApplyState()
    {
        AkUnitySoundEngine.SetOutputVolume(AkUnitySoundEngine.GetOutputID(0, 0), gameManager.IsMuted ? 0f : 1f);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(HandleClick);
    }
}