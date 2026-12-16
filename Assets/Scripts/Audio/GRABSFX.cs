using UnityEngine;
using System;


public class GRABSFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;
    [SerializeField] AK.Wwise.Event Grab;
    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnPlayerPickUp>((Action)playGrab);
    }

    private void playGrab()
    {
        AkUnitySoundEngine.PostEvent("Grab", gameObject);
    }
}
