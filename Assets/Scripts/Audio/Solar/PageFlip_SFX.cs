using UnityEngine;
using UnityEngine.UI;

public class PageFlip_SFX : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event sfx;
    void Awake()
    {
        var boton = GetComponentInParent<Button>();
        if (boton != null)
            boton.onClick.AddListener(PlaySound);
    }

    void OnDestroy()
    {
        var boton = GetComponentInParent<Button>();
        if (boton != null)
            boton.onClick.RemoveListener(PlaySound);
    }
    public void PlaySound()
    {
        sfx.Post(gameObject);
    }
}
