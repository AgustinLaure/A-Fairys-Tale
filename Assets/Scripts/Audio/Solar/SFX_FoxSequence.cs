using UnityEngine;
using System;


public class SFX_FoxSequence : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    [SerializeField] AK.Wwise.Event Bird;
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnBunnyAlert>((Action)playEvent);
    }

    private void playEvent()
    {
        Bird.Post(gameObject);
    }
}
