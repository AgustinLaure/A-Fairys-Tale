using System;
using UnityEngine;
using static PlayerCraft;

public class CraftSFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    public AK.Wwise.Event craftUp;

    void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnCraftMove>((Action<OnCraftMove>)CraftSound);
    }

    private void CraftSound(OnCraftMove Craft)
    {
        if (Craft.move == Move.Up)
        {
            craftUp.Post(gameObject);
        }
    }
}
