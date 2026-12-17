using System;
using UnityEngine;

public class AmbientLayerChange : MonoBehaviour
{
    private ServiceLocator serviceLocator;
    private EventBus eventBus;

    [SerializeField] private AK.Wwise.State layer0;
    [SerializeField] private AK.Wwise.State layer1;
    [SerializeField] private AK.Wwise.State layer2;
    [SerializeField] private AK.Wwise.State layer3;
    [SerializeField] private AK.Wwise.Event PlayAmb;
    [SerializeField] private AK.Wwise.Event StopAmb;

    [SerializeField] private GameplayLevelManager gameplayLevelManager;

    private void Start()
    {
        serviceLocator = ServiceLocator.Instance;
        eventBus = serviceLocator.GetService<EventBus>();

        eventBus.Subscribe<OnLayerChange>((Action<OnLayerChange>)LayerChange);
        eventBus.Subscribe<OnWin>((Action)StopAmbiance);
        eventBus.Subscribe<OnLose>((Action)StopAmbiance);

        
        //como ver en que capa empiezo?
        int currentLayerIndex = gameplayLevelManager.GetCurrentLayerIndex;
        ApplyLayer(currentLayerIndex);

        PlayAmb.Post(gameObject);
    }

    private void LayerChange(OnLayerChange data)
    {
        ApplyLayer(data.newLayer);
    }
    private void ApplyLayer(int layer)
    {
        if (layer == 0)
        {
            layer0.SetValue();
        }
        else
        {
            if (layer == 1)
            {
                layer1.SetValue();
            }
            else if (layer == 2)
            {
                layer2.SetValue();
            } else
            {
                layer3.SetValue();
            }
        }
    }

    private void OnDestroy()
    {
        StopAmbiance();
    }

    private void StopAmbiance()
    {
        StopAmb.Post(gameObject);
    }
}
