using UnityEngine;
using System;


public class GRABDROPSFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;
    [SerializeField] AK.Wwise.Event Grab;
    [SerializeField] AK.Wwise.Event Drop;
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnPlayerPickUp>((Action<OnPlayerPickUp>)playGrab);
        eventBus.Subscribe<OnPlayerDrop>((Action)playDrop);
    }

    private void playGrab(OnPlayerPickUp data)
    {
        Grab.Post(gameObject);
    }
    private void playDrop()
    {
        Drop.Post(gameObject);
    }
}
