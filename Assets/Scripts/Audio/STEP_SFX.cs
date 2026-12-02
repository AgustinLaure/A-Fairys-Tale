using System;
using UnityEngine;

public class STEP_SFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    public AK.Wwise.Event stepSFX;

    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnStep>((Action)HandleStep);
    }

    private void HandleStep()
    {
        stepSFX.Post(gameObject);
    }
}
