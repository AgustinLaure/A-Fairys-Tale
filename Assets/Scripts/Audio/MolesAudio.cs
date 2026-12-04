using System;
using UnityEngine;

public class MolesAudio : MonoBehaviour
{
    [System.Serializable]
    public struct MoleSound
    {
        [SerializeField] public AK.Wwise.Event showSound;
        [SerializeField] public AK.Wwise.Event hideSound;
    }

    private ServiceLocator serviceLocator;
    private EventBus eventBus;
    [SerializeField] private MoleSound[] moleSounds;

    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnMoleShow>((Action<OnMoleShow>)HandleMoleShow);
        eventBus.Subscribe<OnMoleHide>((Action<OnMoleHide>)HandleMoleHide);
    }

    private void HandleMoleShow(OnMoleShow data)
    {
        Debug.Log("mostre");
        moleSounds[data.moleId].showSound.Post(gameObject);
    }

    private void HandleMoleHide(OnMoleHide data)
    {
        Debug.Log("escondi");
        moleSounds[data.moleId].hideSound.Post(gameObject);
    }
}
