using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class CharacterImage : DialoguePresenterBase
{
    [Header("UI Reference")]
    public Image characterImage;

    [Header("Character Sprites")]
    public List<Sprite> characterImages;

    [Header("Yarn")]
    public DialogueRunner dialogueRunner;

    private LinePresenter linePresenter;
    private Sprite jadePortrait;
    private Sprite auntPortrait;
    private Sprite memPortrait;
    private Sprite currentPortrait;
    private Sprite portraitOverride;
    private bool hasPortraitOverride;

    internal bool HasPortrait => currentPortrait != null;

    private void Awake()
    {
        if (dialogueRunner == null) dialogueRunner = GetComponentInParent<DialogueRunner>();
        if (dialogueRunner != null) linePresenter = dialogueRunner.GetComponentInChildren<LinePresenter>(true);
        jadePortrait = FindPortrait("Jade_0") ?? FindPortrait("JadeSmile_0");
        auntPortrait = FindPortrait("AuntWarm_0");
        memPortrait = FindPortrait("MemSpeaking_0");
        if (characterImage != null)
        {
            characterImage.preserveAspect = true;
            characterImage.raycastTarget = false;
        }
        ClearPortrait();
    }

    private void OnEnable()
    {
        if (dialogueRunner == null || characterImage == null) return;
        var presenters = new List<DialoguePresenterBase>(dialogueRunner.DialoguePresenters);
        if (!presenters.Contains(this))
        {
            presenters.Add(this);
            dialogueRunner.DialoguePresenters = presenters;
        }
    }

    public override YarnTask OnDialogueStartedAsync()
    {
        ClearPortrait();
        return YarnTask.CompletedTask;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        // Resolve the portrait on each line so the previous speaker's artwork cannot carry over.
        string speaker = SpeakerName(line.CharacterName);
        Sprite nextPortrait = null;
        if (isActiveAndEnabled && characterImage != null)
        {
            if (string.Equals(speaker, "Jade", StringComparison.OrdinalIgnoreCase)) nextPortrait = jadePortrait;
            else if (string.Equals(speaker, "Aunt", StringComparison.OrdinalIgnoreCase)) nextPortrait = auntPortrait;
            else if (string.Equals(speaker, "Mem", StringComparison.OrdinalIgnoreCase)) nextPortrait = memPortrait;

            if (hasPortraitOverride && nextPortrait != null &&
                (portraitOverride == null || portraitOverride.name.StartsWith(speaker, StringComparison.OrdinalIgnoreCase)))
                nextPortrait = portraitOverride;
        }
        hasPortraitOverride = false;
        portraitOverride = null;
        SetPortrait(nextPortrait);
        return YarnTask.CompletedTask;
    }

    public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] options, LineCancellationToken token)
    {
        ClearPortrait();
        return YarnTask<DialogueOption>.FromResult(null);
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        ClearPortrait();
        return YarnTask.CompletedTask;
    }

    private static string SpeakerName(string speaker)
    {
        if (string.IsNullOrWhiteSpace(speaker)) return string.Empty;
        int direction = speaker.IndexOf('(');
        if (direction >= 0) speaker = speaker.Substring(0, direction);
        return speaker.Trim();
    }

    [YarnCommand("portrait")]
    public void ChangePortrait(string spriteName)
    {
        if (characterImage == null || dialogueRunner == null || !dialogueRunner.IsDialogueRunning) return;
        bool hide = string.Equals(spriteName, "none", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(spriteName, "hide", StringComparison.OrdinalIgnoreCase);
        Sprite requested = hide ? null : FindPortrait(spriteName);
        if (!hide && requested == null)
        {
            Debug.LogWarning($"Portrait sprite '{spriteName}' not found in the Portrait list!", this);
            return;
        }
        // A command can select an expression or hide the portrait for the next spoken line.
        portraitOverride = requested;
        hasPortraitOverride = true;
        if (hide) SetPortrait(null);
    }

    private Sprite FindPortrait(string spriteName)
    {
        if (characterImages != null)
            foreach (Sprite sprite in characterImages)
                if (sprite != null && string.Equals(sprite.name, spriteName, StringComparison.OrdinalIgnoreCase))
                    return sprite;
        return Resources.Load<Sprite>("Prologue/Portraits/" + spriteName);
    }

    private void SetPortrait(Sprite sprite)
    {
        currentPortrait = sprite;
        if (sprite != null && characterImage != null)
        {
            // Aunt's original portraits look left. The text sits to the right of every speaker.
            bool facesLeft = sprite.name.StartsWith("Aunt", StringComparison.OrdinalIgnoreCase);
            characterImage.rectTransform.localScale = new Vector3(facesLeft ? -1f : 1f, 1f, 1f);
        }
        DialogueBehaviour.AlignLinePanel(linePresenter, HasPortrait);
        RefreshPortrait();
    }

    private void LateUpdate() => RefreshPortrait();

    private void RefreshPortrait()
    {
        if (characterImage == null) return;
        bool captionVisible = linePresenter == null || linePresenter.canvasGroup == null || linePresenter.canvasGroup.alpha > .01f;
        bool show = currentPortrait != null && dialogueRunner != null && dialogueRunner.IsDialogueRunning && captionVisible;
        if (show && characterImage.sprite != currentPortrait) characterImage.sprite = currentPortrait;
        if (characterImage.enabled != show) characterImage.enabled = show;
    }

    private void ClearPortrait()
    {
        portraitOverride = null;
        hasPortraitOverride = false;
        SetPortrait(null);
    }

    private void OnDisable() => ClearPortrait();
}
