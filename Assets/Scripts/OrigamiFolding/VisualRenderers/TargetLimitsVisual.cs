using System.Collections.Generic;
using UnityEngine;

public class TargetLimitsVisual : MonoSingleton<TargetLimitsVisual>
{
    [Header("Materials & Line Settings")]
    public Material targetLineMaterial;
    public float maxLineWidth = 0.12f;
    public float minLineWidth = 0.05f;

    [Header("Inactivity Fade In")]
    public float idleDelay = 5f;
    public float idleFadeInDuration = 0.75f;
    public Color idleColor = new Color(1f, 1f, 1f, 0.35f);

    [Header("Step Success Flash")]
    public Color successFlashColor = new Color(0.4f, 1f, 0.4f, 0.65f);
    public float successFadeOutDuration = 0.6f;

    [Header("External Activation")]
    public float externalFadeDuration = 0.25f;
    public bool useLimitValidationColorsWhenForced = true;
    public Color externalDefaultColor = new Color(1f, 1f, 1f, 0.75f);

    private ShapeBorderRenderer maxLimitRenderer;
    private ShapeBorderRenderer minLimitRenderer;
    private ShapeBorderRenderer flashRenderer;
    private Material runtimeFallbackMaterial;

    private bool isInitialized = false;
    private bool hasTargetShape = false;
    private bool isTrackingMoves = false;

    private float idleTimer = 0f;
    private float idleAlphaFactor = 0f;
    private float externalAlphaFactor = 0f;

    private bool isForcedPermanent = false;
    private float forcedDurationRemaining = 0f;

    private Color validationMaxColor = Color.red;
    private Color validationMinColor = Color.red;

    private readonly List<Vector2> lastValidShape = new List<Vector2>();
    private float flashTimeRemaining = 0f;

    public bool IsPermanentlyActive => isForcedPermanent;
    public bool IsExternallyActive => isForcedPermanent || forcedDurationRemaining > 0f;

    private void Start() => InitIfNeeded();

    private void InitIfNeeded()
    {
        if (isInitialized) return;
        isInitialized = true;

        Material lineMat = targetLineMaterial;
        if (lineMat == null)
        {
            Shader defaultShader = Shader.Find("Sprites/Default");
            if (defaultShader != null)
            {
                runtimeFallbackMaterial = new Material(defaultShader);
                lineMat = runtimeFallbackMaterial;
            }
        }

        maxLimitRenderer = CreateLimitRenderer("TargetMaxVisual", maxLineWidth, -0.5f, lineMat);
        minLimitRenderer = CreateLimitRenderer("TargetMinVisual", minLineWidth, -0.4f, lineMat);
        flashRenderer = CreateLimitRenderer("TargetFlashVisual", maxLineWidth, -0.52f, lineMat);

        maxLimitRenderer.gameObject.SetActive(false);
        minLimitRenderer.gameObject.SetActive(false);
        flashRenderer.gameObject.SetActive(false);
    }

    protected override void OnDestroyed()
    {
        if (runtimeFallbackMaterial != null)
        {
            Destroy(runtimeFallbackMaterial);
            runtimeFallbackMaterial = null;
        }
    }

    private ShapeBorderRenderer CreateLimitRenderer(string objectName, float width, float zDepth, Material mat)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, 0f, zDepth);

        var sbr = go.AddComponent<ShapeBorderRenderer>();
        sbr.Setup(width, mat);
        return sbr;
    }

    private void Update()
    {
        InitIfNeeded();

        if (forcedDurationRemaining > 0f)
        {
            forcedDurationRemaining = Mathf.Max(0f, forcedDurationRemaining - Time.deltaTime);
        }

        bool externallyActive = IsExternallyActive;
        float externalStep = externalFadeDuration > 0f ? Time.deltaTime / externalFadeDuration : 1f;
        externalAlphaFactor = Mathf.MoveTowards(externalAlphaFactor, externallyActive ? 1f : 0f, externalStep);

        bool canMove = isTrackingMoves &&
                       (FoldManager.Instance == null ||
                        (FoldManager.Instance.IsLevelActive &&
                         !FoldManager.Instance.IsFlipping &&
                         !FoldManager.Instance.IsComplete));

        if (canMove)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= idleDelay)
            {
                float idleStep = idleFadeInDuration > 0f ? Time.deltaTime / idleFadeInDuration : 1f;
                idleAlphaFactor = Mathf.MoveTowards(idleAlphaFactor, 1f, idleStep);
            }
            else
            {
                idleAlphaFactor = 0f;
            }
        }
        else
        {
            idleTimer = 0f;
            idleAlphaFactor = 0f;
        }

        if (flashTimeRemaining > 0f)
        {
            flashTimeRemaining = Mathf.Max(0f, flashTimeRemaining - Time.deltaTime);
        }

        UpdateVisuals();
    }

    public void SetTargetShape(List<Vector2> shape)
    {
        InitIfNeeded();

        hasTargetShape = shape != null && shape.Count > 0;
        if (hasTargetShape)
        {
            lastValidShape.Clear();
            lastValidShape.AddRange(shape);
        }

        maxLimitRenderer.DrawShape(shape);
        minLimitRenderer.DrawShape(shape);

        isTrackingMoves = hasTargetShape;
        ResetIdleTimer();
        UpdateVisuals();
    }

    public void SetValidationColors(Color maxColor, Color minColor)
    {
        InitIfNeeded();
        validationMaxColor = maxColor;
        validationMinColor = minColor;
        UpdateVisuals();
    }

    public void RegisterMove()
    {
        ResetIdleTimer();
        UpdateVisuals();
    }

    public void FlashStepSuccess()
    {
        InitIfNeeded();
        if (!hasTargetShape || lastValidShape.Count == 0) return;

        flashRenderer.DrawShape(lastValidShape);
        flashTimeRemaining = Mathf.Max(0.01f, successFadeOutDuration);
        ResetIdleTimer();
        UpdateVisuals();
    }

    public void SetPermanentActivation(bool active)
    {
        isForcedPermanent = active;
    }

    public void ActivateForDuration(float duration)
    {
        if (duration <= 0f) return;
        forcedDurationRemaining = Mathf.Max(forcedDurationRemaining, duration);
    }

    public void DeactivateExternal()
    {
        isForcedPermanent = false;
        forcedDurationRemaining = 0f;
    }

    private void ResetIdleTimer()
    {
        idleTimer = 0f;
        idleAlphaFactor = 0f;
    }

    private void UpdateVisuals()
    {
        if (!isInitialized) return;

        if (flashTimeRemaining > 0f)
        {
            float t = successFadeOutDuration > 0f ? (flashTimeRemaining / successFadeOutDuration) : 0f;
            Color flashCol = successFlashColor;
            flashCol.a *= t;
            bool flashVisible = flashCol.a > 0.001f;
            flashRenderer.gameObject.SetActive(flashVisible);
            if (flashVisible) flashRenderer.SetColor(flashCol);
        }
        else
        {
            flashRenderer.gameObject.SetActive(false);
        }

        if (!hasTargetShape)
        {
            maxLimitRenderer.gameObject.SetActive(false);
            minLimitRenderer.gameObject.SetActive(false);
            return;
        }

        Color idleCol = idleColor;
        idleCol.a *= idleAlphaFactor;

        Color extMaxBase = useLimitValidationColorsWhenForced ? validationMaxColor : externalDefaultColor;
        Color extMinBase = useLimitValidationColorsWhenForced ? validationMinColor : externalDefaultColor;

        Color extMax = extMaxBase;
        extMax.a *= externalAlphaFactor;
        Color extMin = extMinBase;
        extMin.a *= externalAlphaFactor;

        Color finalMax;
        Color finalMin;

        if (externalAlphaFactor <= 0.001f)
        {
            finalMax = idleCol;
            finalMin = idleCol;
        }
        else if (idleAlphaFactor <= 0.001f)
        {
            finalMax = extMax;
            finalMin = extMin;
        }
        else
        {
            finalMax = Color.Lerp(idleCol, extMaxBase, externalAlphaFactor);
            finalMax.a = Mathf.Max(idleCol.a, extMax.a);

            finalMin = Color.Lerp(idleCol, extMinBase, externalAlphaFactor);
            finalMin.a = Mathf.Max(idleCol.a, extMin.a);
        }

        bool visible = finalMax.a > 0.001f || finalMin.a > 0.001f;
        maxLimitRenderer.gameObject.SetActive(visible);
        minLimitRenderer.gameObject.SetActive(visible);

        if (visible)
        {
            maxLimitRenderer.SetColor(finalMax);
            minLimitRenderer.SetColor(finalMin);
        }
    }
}
