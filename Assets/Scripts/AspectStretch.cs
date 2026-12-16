using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectStretch : MonoBehaviour
{
    [SerializeField] private float targetAspect = 16f / 9f;

    private void Awake()
    {
        Camera cam = GetComponent<Camera>();
        cam.rect = new Rect(0f, 0f, 1f, 1f);
        cam.aspect = targetAspect;
    }
}