using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialLockedCabinet : MemoryEcho
{
    [SerializeField] private TutorialMemoryState state;
    [SerializeField] private TutorialVisualStateController visuals;
    [SerializeField] private TutorialUIController tutorialUI;
    [SerializeField] private float useRange = 0.2f;
    [Header("Editable cabinet Echo replay")]
    [SerializeField] private MemoryEcho keyEcho;
    [Tooltip("Unlock pose shown during replay, before the cabinet opens.")]
    [SerializeField] private UnityEngine.Sprite replayPlaceholderSprite;
    [Tooltip("Height of Mum's key-using pose in world units, including sprite padding.")]
    [SerializeField, Min(0.01f)] private float replayHeight = 0.77f;
    [Tooltip("World-space offset from the cabinet interaction area to Mum's sprite pivot. Aligns the outstretched hand with the lock and feet with the floor.")]
    [SerializeField] private Vector2 replayOffset = new Vector2(-0.16f, -0.07f);
    [SerializeField] private float replayDuration = 1f;
    [SerializeField] private UnityEngine.Events.UnityEvent replayCompleted = new UnityEngine.Events.UnityEvent();
    private readonly CabinetEchoReplay replay = new CabinetEchoReplay();
    private EchoReplayVisual replayImage;
    private Coroutine replayRoutine;
    private TutorialMemoryEffects.CabinetMotion cabinetMotion;
    [SerializeField] private float useHoldDuration = 0.4f;
    private float holdElapsed;
    private bool holdTriggered;
    private Interactor player;
    private Collider2D interactionArea;

    private PlayerInputSystem playerInputSystem;
    private InputAction useEcho1Key;

    void Awake()
    {
        playerInputSystem = new PlayerInputSystem();
        useEcho1Key = playerInputSystem.MemoryWorld.UseEcho1;
    }

    // Setup echo key, base doesn't have OnEnable class so no need base.OnEnable();
    void OnEnable() => useEcho1Key.Enable();

    private void Start()
    {
        player = FindAnyObjectByType<Interactor>();
        interactionArea = GetComponent<Collider2D>();
    }
    private bool IsOpen => visuals != null && visuals.openCabinetWithRecorder != null &&
        visuals.openCabinetWithRecorder.activeSelf;
    private bool Blocked => Time.timeScale <= 0f || (tutorialUI != null && (tutorialUI.ExternalInputBlocked ||
        ((tutorialUI.manualPanel != null && tutorialUI.manualPanel.activeSelf) ||
         (tutorialUI.settingsPanel != null && tutorialUI.settingsPanel.activeSelf))));
    public override bool IsInteractable => !IsOpen && !Blocked && !replay.Playing;
    public override string InteractionHint => "Hold 1";
    protected new void Update()
    {
        base.Update();
        if (Blocked || !IsInteractable) { 
            holdElapsed = 0f;
            holdTriggered = false;
            return;
        }
        interactionPrompt = state != null && state.EchoStored(0)
            ? "Use Key Echo: hold 1" : "Locked - capture the Key Echo first";
        bool held = useEcho1Key.IsPressed();
        bool near = player != null && interactionArea != null && Vector2.Distance(player.transform.position,
            interactionArea.ClosestPoint(player.transform.position)) <= useRange;
        if (!held || !near || state == null)
        { 
            holdElapsed = 0f;
            holdTriggered = false;
            return; 
        }
        if (!holdTriggered)
        {
            holdElapsed += Time.deltaTime;
            if (holdElapsed >= Mathf.Max(0.1f, useHoldDuration)) { holdTriggered = true; TryUseKeyEcho(); }
        }
    }
    public void TryUseKeyEcho()
    {
        bool near = player != null && interactionArea != null &&
            Vector2.Distance(player.transform.position,
                interactionArea.ClosestPoint(player.transform.position)) <= useRange;
        if (state == null || visuals == null || !near || Blocked || IsOpen || replay.Playing) return;
        if (LevelInventory.Instance.memoryEchoes.Where(echo => echo.echoIndex == 0) == null)
        {
            ExplainMissingEcho();
            return;
        }
        if (!replay.Begin(true, near, Blocked, IsOpen)) return;
        replayRoutine = StartCoroutine(PlayCabinetReplay());
    }

    private void ExplainMissingEcho()
    {
        state.ShowAlert("No Echo stored. Capture the Cabinet Key Echo first.");
        state.TryQueueGuidance("Tutorial_Cabinet_Locked");
    }

    private IEnumerator PlayCabinetReplay()
    {
        if (replayImage == null)
            replayImage = CreateReplayVisual("Cabinet_Key_Echo_Replay", replayPlaceholderSprite, replayHeight, "MumEcho/Unlock");
        Vector3 origin = interactionArea != null ? interactionArea.bounds.center : transform.position;
        origin += (Vector3)replayOffset;
        yield return PlayReplayVisual(replayImage, origin, replayDuration, () => Blocked, goldOutline: true, onAction: DrawCabinetAction);
        while (Blocked) yield return null;

        replayRoutine = null;
        if (!replay.Finish())
        {
            ResetReplay();
            yield break;
        }
        visuals.OpenCabinet();
        ClearCabinetMotion();
        AudioManager.Instance?.PlayInteraction();
        state.DiscoverEcho(1);
        replayCompleted.Invoke();
    }

    private void DrawCabinetAction(float progress)
    {
        // Frame four turns the wrist. The latch turns with it and the door swings as the hand withdraws.
        float turnStart = EchoReplayVisual.PoseStart(4);
        if (progress < turnStart || !state.EchoStored(0) || visuals.openCabinetWithRecorder == null) return;
        if (cabinetMotion == null)
        {
            cabinetMotion = TutorialMemoryEffects.CabinetMotion.Create(transform, GetComponent<SpriteRenderer>(),
                visuals.openCabinetWithRecorder.GetComponent<SpriteRenderer>());
            if (cabinetMotion == null) return;
            AudioManager.Instance?.PlayKeyTurn();
        }
        cabinetMotion.Draw(Mathf.InverseLerp(turnStart, 1f, progress) * TutorialMemoryEffects.CabinetMotion.Duration);
    }

    public void ResetReplay()
    {
        if (replayRoutine != null) StopCoroutine(replayRoutine);
        replayRoutine = null;
        ClearCabinetMotion();
        replay.Reset();
        holdElapsed = 0f; holdTriggered = false;
        if (replayImage != null) replayImage.ResetVisual();
    }

    private void ClearCabinetMotion()
    {
        cabinetMotion?.Remove();
        cabinetMotion = null;
    }
    protected override void OnDisable() { 
        base.OnDisable(); 
        ResetReplay(); 
        useEcho1Key.Disable();
    }
    // E asks Mem for guidance; only the dedicated 1 input replays the stored Echo.
    public override void Interact()
    {
        if (!IsInteractable || state == null) return;
        if (!state.EchoStored(0)) ExplainMissingEcho();
        else state.TryQueueGuidance("Tutorial_Key_Echo_Captured");
    }
}
