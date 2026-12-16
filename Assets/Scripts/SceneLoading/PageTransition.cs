using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PageTransition : MonoBehaviour
{
    [Header("Rig & Rendering")]
    [SerializeField] private Camera transitionCamera;
    [SerializeField] private GameObject transitionCanvas;
    [SerializeField] private RawImage coverPageImage;
    [SerializeField] private RawImage nextPageImage;

    [Header("Zoom")]
    [SerializeField] private RectTransform mainTransform;
    [SerializeField] private Vector3 zoomedOutScale = new Vector3(0.75f, 0.75f, 1f);
    [SerializeField] private float zoomOutTime = 0.5f;
    [SerializeField] private float zoomInTime = 1.0f;

    [Header("Page Flip")]
    [SerializeField] private RectTransform coverTransform;
    [SerializeField] private float pageAnimationTime = 1.0f;
    [SerializeField] private float endAngle = -180f;
    [SerializeField] private float transitionWaitTime = 0.25f;

    [Header("Background")]
    [SerializeField] private RectTransform backTransform;

    [Header("Cover Slide")]
    [SerializeField] private float coverSlideOffsetX = -100f;
    [SerializeField] private float coverTargetScale = 1.25f;
    [SerializeField] private bool disableCoverAfterSlide = true;

    public Camera TransitionCamera => transitionCamera;

    private RenderTexture firstPageRT;
    private RenderTexture secondPageRT;

    public bool zoomOut = true;

    private void Awake()
    {
        transitionCanvas.SetActive(false);
        transitionCamera.enabled = false;
    }

    private void OnDestroy()
    {
        ReleaseRenderTexture(ref firstPageRT);
        ReleaseRenderTexture(ref secondPageRT);
    }

    public IEnumerator CaptureFirstPage()
    {
        yield return new WaitForEndOfFrame();

        firstPageRT = CreateRenderTexture(depth: 0);
        ScreenCapture.CaptureScreenshotIntoRenderTexture(firstPageRT);

        coverPageImage.texture = firstPageRT;
        coverPageImage.uvRect = SystemInfo.graphicsUVStartsAtTop
            ? new Rect(0f, 1f, 1f, -1f)
            : new Rect(0f, 0f, 1f, 1f);
    }

    public void CaptureSecondPage(Camera sceneCamera)
    {
        if (sceneCamera == null) return;

        secondPageRT = CreateRenderTexture(depth: 24);

        RenderTexture previousTarget = sceneCamera.targetTexture;
        sceneCamera.targetTexture = secondPageRT;
        sceneCamera.Render();
        sceneCamera.targetTexture = previousTarget;

        nextPageImage.texture = secondPageRT;
    }

    public void BeginSwap(Camera sceneCamera)
    {
        mainTransform.localScale = Vector3.one;
        backTransform.localScale = Vector3.one;

        transitionCanvas.SetActive(true);
        transitionCamera.enabled = true;

        if (sceneCamera != null)
        {
            sceneCamera.enabled = false;
        }
    }

    public void EndSwap(Camera sceneCamera)
    {
        if (sceneCamera != null)
        {
            sceneCamera.enabled = true;
        }

        transitionCamera.enabled = false;
        transitionCanvas.SetActive(false);
    }

    public IEnumerator PlayTransition()
    {
        yield return ZoomOutCoroutine();
        yield return PageFlipCoroutine();
        yield return new WaitForSecondsRealtime(transitionWaitTime);
        yield return ZoomInCoroutine();
    }

    private IEnumerator ZoomOutCoroutine()
    {
        if (!zoomOut) yield break;

        float elapsed = 0f;

        while (elapsed < zoomOutTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / zoomOutTime));

            mainTransform.localScale = Vector3.Lerp(Vector3.one, zoomedOutScale, t);
            yield return null;
        }

        mainTransform.localScale = zoomedOutScale;
    }

    private IEnumerator PageFlipCoroutine()
    {
        float elapsed = 0f;
        Quaternion startRot = coverTransform.localRotation;
        Quaternion endRot = Quaternion.Euler(0f, endAngle, 0f);

        while (elapsed < pageAnimationTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / pageAnimationTime));

            coverTransform.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        coverTransform.localRotation = endRot;
    }

    private IEnumerator ZoomInCoroutine()
    {
        if (!zoomOut) yield break;

        float elapsed = 0f;

        float coverStartScale = coverTransform.localScale.x;
        Vector2 coverStartPos = coverTransform.anchoredPosition;
        Vector2 coverEndPos = coverStartPos + new Vector2(coverSlideOffsetX, 0f);

        while (elapsed < zoomInTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / zoomInTime));

            mainTransform.localScale = Vector3.Lerp(zoomedOutScale, Vector3.one, t);

            float coverScale = Mathf.Lerp(coverStartScale, coverTargetScale, t);
            coverTransform.localScale = new Vector3(coverScale, coverScale, 1f);
            coverTransform.anchoredPosition = Vector2.Lerp(coverStartPos, coverEndPos, t);

            yield return null;
        }

        mainTransform.localScale = Vector3.one;
        coverTransform.anchoredPosition = coverEndPos;

        if (disableCoverAfterSlide)
        {
            coverTransform.gameObject.SetActive(false);
        }
    }

    private RenderTexture CreateRenderTexture(int depth)
    {
        RenderTexture rt = new RenderTexture(Screen.width, Screen.height, depth);
        rt.Create();
        return rt;
    }

    private void ReleaseRenderTexture(ref RenderTexture rt)
    {
        if (rt == null) return;

        rt.Release();
        Destroy(rt);
        rt = null;
    }
}