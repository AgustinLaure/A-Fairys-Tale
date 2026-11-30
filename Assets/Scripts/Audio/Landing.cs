using UnityEngine;
using System;


public class Landing : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;
    [SerializeField] AK.Wwise.Event Landing_character;
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnPlayerLandAnimStarted>((Action)playLanding);
    }

    private void playLanding()
    {
        AkUnitySoundEngine.PostEvent("Landing_character", gameObject);
    }
}