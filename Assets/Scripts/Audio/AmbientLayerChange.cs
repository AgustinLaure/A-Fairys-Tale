using System;
using UnityEngine;

public class AmbientLayerChange : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    [SerializeField] private AK.Wwise.State layer0;
    [SerializeField] private AK.Wwise.State layer1;
    [SerializeField] private AK.Wwise.State layer2;

    [SerializeField] private GameplayLevelManager gameplayLevelManager;

    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnLayerChange>((Action<OnLayerChange>)LayerChange);

        //como ver en que capa empiezo?
        int currentLayerIndex = gameplayLevelManager.GetCurrentLayerIndex;
    }


    private void LayerChange(OnLayerChange data)
    {
        if (data.newLayer == 0)
        {
            layer0.SetValue();
        }
        else
        {
            if (data.newLayer == 1)
            {
                layer1.SetValue();
            }
            else
            {
                layer2.SetValue();
            }
        }
    }
}
