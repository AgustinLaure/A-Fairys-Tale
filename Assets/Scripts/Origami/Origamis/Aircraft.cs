using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Aircraft : Origami
{
    [Header("References")]
    private InputHandler inputHandle;
    private InputAction cursorPosAction;
    private InputAction usePropAction;

    private EventBus eventBus;
    private bool aimAnimEnded = false;
    private bool throwAnimEnded = false;
    private LevelManager levelManager;

    [Header("Config")]
    [SerializeField] private float impulse;
    [SerializeField] private float accel;
    [SerializeField] private float accelDuration;
    [SerializeField] private float timeToEnablePlayerCollision;
    [SerializeField] private float rotationThreshold;
    [SerializeField] private GameObject aircraftTrace;

    [SerializeField] private SpriteRenderer baseFormSpriteRenderer;
    [SerializeField] private SpriteRenderer[] traces;

    private Vector3 direction;
    private bool shouldLaunch = false;

    private Coroutine throwCoroutine = null;

    private float accelDurationTimer = 0f;

    private readonly Quaternion facingLeftRotation = Quaternion.Euler(0f, 0, 0f);
    private readonly Quaternion facingRightRotation = Quaternion.Euler(0f, 180f, 0f);
    private Plane levelPlane = new Plane(Vector3.forward, Vector3.zero);

    private const ForceMode launchForceMode = ForceMode.VelocityChange;
    private const ForceMode accelForceMode = ForceMode.Acceleration;

    private Quaternion lastDesiredRotation;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        areaCollider.OnColliderEntered += HandleCollision;

        levelManager = ServiceLocator.Instance.GetService<LevelManager>();
        crumpleColliderSize = 0.06f;
    }

    protected override void Start()
    {
        base.Start();

        baseLayer = LayerMask.NameToLayer("Prop");

        ServiceLocator serviceLocator = ServiceLocator.Instance;

        inputHandle = serviceLocator.GetService<InputHandler>();

        cursorPosAction = inputHandle.playerInput.actions["CursorPos"];
        usePropAction = inputHandle.playerInput.actions["UseProp"];

        eventBus = serviceLocator.GetService<EventBus>();
        eventBus.Subscribe<OnPlayerAimAnimFinished>((Action)HandleAimAnimFinish);
        eventBus.Subscribe<OnPlayerThrowAnimFinished>((Action)HandleThrowAnimFinish);
    }

    private void Update()
    {
        if (!isCrumpled)
        {
            Vector2 linearVelocity = rb.linearVelocity;

            if (linearVelocity.x != 0f || linearVelocity.y != 0f)
            {
                Vector3 linear = linearVelocity;

                Vector3 newUp = linear.x >= 0f ? Vector3.Cross(linear, Vector3.forward) : Vector3.Cross(Vector3.forward, linear);

                transform.rotation = Quaternion.LookRotation(linear, newUp);
            }
        }
    }

    private void FixedUpdate()
    {
        if (shouldLaunch)
        {
            rb.AddForce(direction * impulse, launchForceMode);
            shouldLaunch = false;
        }

        accelDurationTimer += Time.deltaTime;

        if (accelDurationTimer < accelDuration)
        {
            float thisFrameAccel = accel - (accelDurationTimer / accelDuration);

            rb.AddForce(direction * thisFrameAccel, accelForceMode);
        }
    }

    private void HandleCollision(Collision collision)
    {
        if (!isCrumpled)
        {
            Crumple();
        }
    }

    private void Launch()
    {
        shouldLaunch = true;

        //Assumes player is child of layer and origami is child of pivot
        transform.parent = transform.parent.parent.parent;
    }

    public override void Action()
    {
        if (throwCoroutine == null)
        {
            throwCoroutine = StartCoroutine(ThrowCoroutine());
        }
    }

    public override void Enable()
    {
        origamiRenderer.SetActive(true);
        EnableRigidBody();
    }

    private void HandleRotation()
    {
        Vector3 mouseWorldPosition = GetMouseWorldPosition();

        float centerX = transform.position.x;

        Quaternion desiredRotation = Quaternion.identity;

        if (mouseWorldPosition.x > transform.position.x + rotationThreshold)
        {
            desiredRotation = facingLeftRotation;
        }
        else if (mouseWorldPosition.x < transform.position.x - rotationThreshold)
        {
            desiredRotation = facingRightRotation;
        }
        else
        {
            return;
        }

        if (desiredRotation != lastDesiredRotation)
        {
            lastDesiredRotation = desiredRotation;
            eventBus.Raise<OnRotatePlayer>(desiredRotation);
        }
    }

    public override void Disable()
    {
        origamiRenderer.SetActive(false);
        DisableRigidBody();
    }

    public void HandleAimAnimFinish()
    {
        aimAnimEnded = true;
    }

    public void HandleThrowAnimFinish()
    {
        throwAnimEnded = true;
    }

    public IEnumerator ThrowCoroutine()
    {
        aimAnimEnded = false;
        eventBus.Raise<OnPlayerAim>();

        yield return new WaitUntil(() => aimAnimEnded);

        foreach (SpriteRenderer trace in traces)
        {
            trace.sortingLayerID = baseFormSpriteRenderer.sortingLayerID;
            trace.sortingLayerName = baseFormSpriteRenderer.sortingLayerName;
        }

        bool hasClicked = false;
        aircraftTrace.gameObject.SetActive(true);
        while (!hasClicked)
        {
            yield return null;

            cursorPosition = cursorPosAction.ReadValue<Vector2>();
            HandleRotation();

            Vector3 mouseWorldPos = GetMouseWorldPosition();
            Vector3 aimDir = mouseWorldPos - aircraftTrace.transform.position;
            aimDir.z = 0f;

            Vector2 dirNormalized = ((Vector2)aimDir).normalized;
            float angle = Mathf.Atan2(dirNormalized.y, dirNormalized.x) * Mathf.Rad2Deg;

            aircraftTrace.gameObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);

            hasClicked = usePropAction.WasPressedThisFrame();
        }

        aircraftTrace.gameObject.SetActive(false);

        Vector3 cursorPos = GetMouseWorldPosition();

        eventBus.Raise<OnPlayerThrow>();
        yield return new WaitUntil(() => throwAnimEnded);

        direction = Vector3.Normalize(cursorPos - transform.position);

        Enable();
        Launch();

        eventBus.Raise<OnOrigamiUsed>("Aircraft");

        yield return new WaitForSeconds(timeToEnablePlayerCollision);

        sphereCollider.gameObject.layer = baseLayer;

        AddToCurrentLayer();

        throwCoroutine = null;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        areaCollider.OnColliderEntered -= HandleCollision;
    }
}


