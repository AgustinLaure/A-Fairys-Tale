using UnityEngine;

public class AudioSingletonTemplate : MonoBehaviour
{
    //cambiar "template" en la clasa por lo que se necesite
    private static AudioSingletonTemplate instance;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

    }
}
