using System;
using UnityEngine;


public class FROG_SFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    public AK.Wwise.Event frogSFX;

    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnOrigamiUsed>((Action<OnOrigamiUsed>)playFrog);
    }

    private void playFrog(OnOrigamiUsed data)
    {

        if (data.tag == "Frog")
        {
            frogSFX.Post(gameObject);
            Debug.Log("FUNCIONO");
        }
    }
}