using UnityEngine;
using System;

public class GIANTMUSHROOM_SFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;
    [SerializeField] AK.Wwise.Event GiantmushrromActivate;
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnGiantmushroomActivated>((Action)playSound);
    }

    private void playSound()
    {
        GiantmushrromActivate.Post(gameObject);
    }
}