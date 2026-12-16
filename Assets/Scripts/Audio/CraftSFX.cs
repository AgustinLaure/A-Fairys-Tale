using System;
using UnityEngine;
using static PlayerCraft;

public class CraftSFX : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    public AK.Wwise.Event craftUp;
    public AK.Wwise.Event craftDown;
    public AK.Wwise.Event craftLeft;
    public AK.Wwise.Event craftRight;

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
        if (Craft.move == Move.Down)
        {
            craftDown.Post(gameObject);
        }
        if (Craft.move == Move.Right)
        {
            craftRight.Post(gameObject);
        }
        if (Craft.move == Move.Left)
        {
            craftLeft.Post(gameObject);
        }

    }
}
