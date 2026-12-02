using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Crane : Origami
{
    [Header("References")]
    [SerializeField] private GameObject pivot;
    [SerializeField] private AreaTrigger playerTrigger;
    [SerializeField] private Trace startPath;
    [SerializeField] private Trace endPath;
    [SerializeField] private Transform propPoint;
    [SerializeField] private Trace trace;
    //[SerializeField] private Rigidbody rb;


    private InputHandler inputHandle;
    private InputAction cursorPosAction;
    private InputAction usePropAction;
    private EventBus eventBus;
    private bool aimAnimEnded = false;
    private bool throwAnimEnded = false;

    [Header("Configs")]

    //Time to reach objective
    [SerializeField] private float flySpeed;
    [SerializeField] private float flyAwaySpeed;
    [SerializeField] private float timeToDisappear;
    [SerializeField] private float traceFadeTime;

    private bool shouldLaunch = false;
    private const float epsilon = 1e-06f;

    public const string CraneTag = "Crane";

    private readonly Quaternion facingLeftRotation = Quaternion.Euler(0f, 0, 0f);
    private readonly Quaternion facingRightRotation = Quaternion.Euler(0f, 180f, 0f);
    private Plane levelPlane = new Plane(Vector3.forward, Vector3.zero);
    private const ForceMode launchForceMode = ForceMode.VelocityChange;

    private Vector3 currentTarget = Vector3.zero;

    private Vector3 startObjectivePos = Vector3.zero;
    private Vector3 endObjectivePos = Vector3.zero;

    private Prop currentProp = null;

    private Coroutine throwCoroutine = null;

    private Coroutine flyCoroutine = null;

    private bool canPickUp = true;

    private int currentId = 0;

    public int GetCurrentId { get { return currentId; } }

    private void Awake()
    {
        playerTrigger.OnTriggerEntered += HandleTriggerEnter;
    }

    protected override void Start()
    {
        base.Start();

        mainCamera = Camera.main;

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
        if (currentProp != null)
        {
            Debug.Log(gameObject.GetEntityId() + "lo muevo");
            currentProp.transform.position = propPoint.position;
        }
    }

    private void Launch()
    {
        transform.parent = transform.parent.parent.parent;
    }

    public override void Enable()
    {
        origamiRenderer.SetActive(true);
        //EnableRigidBody(rb);
    }

    public override void Disable()
    {
        origamiRenderer.SetActive(false);
        //DisableRigidBody(rb);
    }

    public override void Action()
    {
        if (throwCoroutine == null)
        {
            throwCoroutine = StartCoroutine(ThrowCoroutine());
        }
    }

    public IEnumerator ThrowCoroutine()
    {
        yield return null;
        aimAnimEnded = false;
        eventBus.Raise<OnPlayerAim>();

        yield return new WaitUntil(() => aimAnimEnded);

        bool hasClicked = false;
        while (!hasClicked)
        {
            yield return null;

            cursorPosition = cursorPosAction.ReadValue<Vector2>();

            hasClicked = usePropAction.WasPressedThisFrame();
        }

        Vector3 cursorPos = GetMouseWorldPosition();

        startObjectivePos = cursorPos;
        startPath.SetPoints(transform.position, cursorPos, 0);
        startPath.SetVisibility(true);

        hasClicked = false;

        while (!hasClicked)
        {
            yield return null;

            cursorPosition = cursorPosAction.ReadValue<Vector2>();

            hasClicked = usePropAction.WasPressedThisFrame();
        }

        cursorPos = GetMouseWorldPosition();
        endObjectivePos = cursorPos;
        endPath.SetPoints(startObjectivePos, cursorPos, 1);
        endPath.SetVisibility(true);

        currentTarget = startObjectivePos;

        throwAnimEnded = false;
        eventBus.Raise<OnPlayerThrow>();
        yield return new WaitUntil(() => throwAnimEnded);

        Enable();
        Launch();

        if (flyCoroutine == null)
        {
            flyCoroutine = StartCoroutine(FlyCoroutine());
        }

        eventBus.Raise<OnOrigamiUsed>("Crane");

        sphereCollider.gameObject.layer = baseLayer;

        AddToCurrentLayer();

        throwCoroutine = null;
    }

    private IEnumerator FlyCoroutine()
    {
        Vector3 direction = Vector3.Normalize(currentTarget - pivot.transform.position);

        while (Vector3.Dot(currentTarget, direction) > Vector3.Dot(pivot.transform.position, direction))
        {
            pivot.transform.position += direction * (flySpeed * Time.deltaTime);
            yield return null;
        }

        pivot.transform.position = currentTarget;

        currentId = 1;

        StartCoroutine(TraceFadeOut(startPath));

        currentTarget = endObjectivePos;

        direction = Vector3.Normalize(currentTarget - pivot.transform.position);

        while (Vector3.Dot(currentTarget, direction) > Vector3.Dot(pivot.transform.position, direction))
        {
            pivot.transform.position += direction * (flySpeed * Time.deltaTime);
            yield return null;
        }

        pivot.transform.position = currentTarget;

        if (currentProp != null)
        {
            currentProp.EnableRigidBody();
            currentProp = null;
            canPickUp = false;
        }

        StartCoroutine(TraceFadeOut(endPath));

        canPickUp = false;

        Vector3 randomDirection = Vector3.up;

        randomDirection.x = UnityEngine.Random.Range(-1f, 1f);
        randomDirection.Normalize();

        float t = 0f;

        while (t < timeToDisappear)
        {
            t += Time.deltaTime;

            pivot.transform.position += randomDirection * (flyAwaySpeed * Time.deltaTime);

            yield return null;
        }

        currentId = 0;
        shouldLaunch = false;
        currentTarget = Vector3.zero;
        startObjectivePos = Vector3.zero;
        endObjectivePos = Vector3.zero;
        throwCoroutine = null;
        canPickUp = true;
        aimAnimEnded = false;
        throwAnimEnded = false;
        currentProp = null;
        pivot.transform.localPosition = Vector3.zero;

        origamiPool.ReturnOrigami(gameObject, typeof(Crane));

        flyCoroutine = null;
    }

    private IEnumerator TraceFadeOut(Trace trace)
    {
        float t = 1f;

        while (t > 0f)
        {
            t -= Time.deltaTime / traceFadeTime;

            trace.SetPointsAlpha(t);

            yield return null;
        }

        trace.SetPointsAlpha(0);
        trace.SetVisibility(false);
    }

    private void HandleTriggerEnter(Collider collider)
    {
        if (canPickUp)
        {
            if (collider.transform.IsChildOf(transform))
            {
                return;
            }

            if (currentProp == null)
            {
                Prop propAux = collider.GetComponentInParent<Prop>();
                Origami origamiCheck = collider.GetComponentInParent<Origami>();

                if (propAux != null && origamiCheck == null)
                {
                    currentProp = propAux;
                    currentProp.DisableRigidBody();
                    currentProp.transform.position = propPoint.position;
                }
            }
        }
    }

    public void HandleAimAnimFinish()
    {
        if (throwCoroutine == null)
        {
            return;
        }

        aimAnimEnded = true;
    }

    public void HandleThrowAnimFinish()
    {
        if (throwCoroutine == null)
        {
            return;
        }

        throwAnimEnded = true;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        playerTrigger.OnTriggerEntered -= HandleTriggerEnter;
    }
}
