using UnityEngine;

public class AkEventTrigger : MonoBehaviour
{
    [SerializeField] public AK.Wwise.Event evento;
    public void EventHandler()
    {
        evento.Post(gameObject);
    }
}
