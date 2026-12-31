using System.ComponentModel;
using UnityEngine;
using System;
using System.Collections;
using Unity.InferenceEngine;
using UnityEngine.InputSystem;

// Click Echo once, show animation
// Animation waits for player to press again to collect
// After collect, add into LevelInventory.
public class MemoryEcho : Collectible
{
    [Space(30)]
    [Header("[Memory Echo]\nEcho Related Settings")]
    [Tooltip("Uniquely identified per scene")]
    public int echoIndex;
    [Tooltip("Able to be capture directly?")]
    [SerializeField] private bool canBeDirectlyCaptured = false;

    [Tooltip("A series of animation packed into a Prefab, to be played whenever the echo is used. If empty, fallback to Sprite (From Parent Class)")]
    [SerializeField] private GameObject echoReplay;
    [Header("Preview Display")]
    [SerializeField] private Sprite previewSprite;
    [Tooltip("Where the preview sprite pose folder is")]
    [SerializeField] private string previewSpritePoseFolder = "MumEcho/Reach";

    [SerializeField, Min(0.01f)] private float previewHeight = 0.8f;
    [SerializeField] private Vector2 previewOffset = new Vector2(-0.14f, -0.33f);
    [SerializeField, Min(0.01f)] private float previewDuration = 0.3f;

    // Runtime vars
    private EchoCaptureSequence sequence = new EchoCaptureSequence(); // State / Phase of Memory Echo capturing
    private EchoReplayVisual shortcutVisual; // ???
    private EchoReplayVisual preview; // Preview Animation
    // Hinting player to release interaction key
    private Sprite replaySprite => previewSprite != null ? previewSprite : FallbackSprite;
    private bool hasAnimatedReveal;
    public bool CanCapture => sequence?.Current == EchoCaptureSequence.Phase.ReadyToCapture && !IsStored;
    public override bool IsInteractable => sequence.Current != EchoCaptureSequence.Phase.Playing;
    bool Blocked => Time.timeScale <= 0f; // Conditions where animations are paused
    private Coroutine animationRoutine;
    private Coroutine shortcutRoutine; // What is shortcut routine for? Not in use?
    private static Sprite fallbackSprite; // Will be white square if echoReplay / sprite is null 
    protected static Sprite FallbackSprite => fallbackSprite != null ? fallbackSprite :
        fallbackSprite = Sprite.Create(Texture2D.whiteTexture,
            new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
            new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width / 0.18f);

    protected EchoReplayVisual CreateReplayVisual(string visualName, Sprite image, float height = 0.38f, string poseFolder = null) =>
        EchoReplayVisual.Create(transform, echoReplay, image != null ? image : FallbackSprite, visualName, height, poseFolder);

    // Hard coded echo replay animation for using echo
    protected IEnumerator PlayReplayVisual(EchoReplayVisual visual, Vector3 position,
        float holdSeconds, Func<bool> blocked, bool goldOutline = false, Action<float> onAction = null)
    {
        visual.RevealAt(position, goldOutline);
        yield return visual.FadeTo(0.85f, 0.3f, blocked);
        yield return visual.Hold(holdSeconds, blocked, onAction);
        yield return visual.FadeTo(0f, 0.3f, blocked);
        visual.ResetVisual();
    }
    public bool IsStored => LevelInventory.Instance != null && LevelInventory.Instance.memoryEchoes.Contains(this);

    public override void Interact()
    {
        if (canBeDirectlyCaptured)
        {
            Collect();
            return;
        }
        switch (sequence.Current)
        {
            case EchoCaptureSequence.Phase.Idle:
                sequence.Begin(); // Update Phase
                animationRoutine = StartCoroutine(PlayPreview()); // Play Preview Animation
                break;
            case EchoCaptureSequence.Phase.Playing:
                // If preview animation is playing, interact again = skip the rest
                sequence.FinishPreview();
                break;
            case EchoCaptureSequence.Phase.ReadyToCapture:
                if (CanCapture)
                {
                    Collect();
                }
                break;
            case EchoCaptureSequence.Phase.Captured:
                // Allow capture again
                sequence.Reset();
                return;
        }
    }
    public override void OnCollect()
    {
        base.OnCollect();
        sequence.Capture(); // Upadte phase
        MemoryCollectionEffects.EchoCaptured(transform);
        animationRoutine = StartCoroutine(HidePreview());
    }

    // Generic slot replay is presentation only; target interactions validate world actions.
    public virtual void TriggerEchoFunction()
    {
        if (!IsStored || shortcutRoutine != null || echoReplay == null || Time.timeScale <= 0f ||
            (GameController.Instance != null && GameController.Instance.isPaused)) return;
        if (shortcutVisual == null) shortcutVisual = CreateReplayVisual("Echo_Replay", sprite);
        shortcutRoutine = StartCoroutine(PlayShortcut());
    }
    private IEnumerator PlayShortcut()
    {
        yield return PlayReplayVisual(shortcutVisual, transform.position, 1f,
            () => Time.timeScale <= 0f || (GameController.Instance != null && GameController.Instance.isPaused));
        shortcutRoutine = null;
    }
    private IEnumerator PlayPreview()
    {
        // Create preview object
        if (preview == null) 
            preview = CreateReplayVisual($"{displayName}_Echo_Preview", replaySprite, previewHeight, previewSpritePoseFolder);
        
        // Define position of preview animation
        Vector3 position = GetComponent<Collider2D>().bounds.center + (Vector3)previewOffset;
        if (hasAnimatedReveal) preview.RevealAt(position);
        else preview.RevealWithRisingOutline(position);

        yield return preview.FadeTo(0.85f, previewDuration, () => Blocked);
        if (preview.HasPoses) yield return preview.Hold(1f, () => Blocked);

        hasAnimatedReveal = true;
        sequence.FinishPreview();
        animationRoutine = null;
    }

    // Hide the preview object, on collect.
    private IEnumerator HidePreview()
    {
        if (preview != null)
        {
            yield return preview.FadeTo(0f, previewDuration, () => Blocked);
            preview.ResetVisual();
        }
        animationRoutine = null;
    }

    public void ResetPreview(bool resetFirstReveal = false)
    {
        if (animationRoutine != null) StopCoroutine(animationRoutine);
        animationRoutine = null; 
        sequence?.Reset();
        if (resetFirstReveal) hasAnimatedReveal = false;
        if (preview != null) preview.ResetVisual();
    }

    // Hardcoded
    public override string InteractionHint
    {
        get
        {
            if (IsStored) return "Echo stored";
            if (sequence.Current == EchoCaptureSequence.Phase.Idle) return "Hold E to reveal";
            if (sequence.Current == EchoCaptureSequence.Phase.Playing) return "Revealing Echo...";
            return CanCapture ? "Hold E to capture" : "Hold E to reveal";
        }
    }
    protected virtual void OnDisable()
    {
        if (shortcutRoutine != null) StopCoroutine(shortcutRoutine);
        shortcutRoutine = null;
        if (shortcutVisual != null) shortcutVisual.ResetVisual();

        if (animationRoutine != null || sequence?.Current == EchoCaptureSequence.Phase.Playing) ResetPreview();
        else if (preview != null) preview.ResetVisual();
    }
}

public sealed class EchoCaptureSequence
{
    /*
        Phase of Capturing an Echo:
        1. Interact Once to Review - Spawn echoReplay / sprite (Fallback)
        2. Interact Again to Capture
    */
    public enum Phase { Idle, Playing, ReadyToCapture, Captured }
    public Phase Current { get; private set; }
    public void Begin()
    {
        Current = Phase.Playing;
    }
    public void FinishPreview() 
    { 
        Current = Phase.ReadyToCapture; 
    }
    public void Capture()
    {
        if (Current != Phase.ReadyToCapture) return;
        Current = Phase.Captured;
    }

    // Allow Capture again
    public void Reset() => Current = Phase.Idle;
}

// CabinetEchoReplay??