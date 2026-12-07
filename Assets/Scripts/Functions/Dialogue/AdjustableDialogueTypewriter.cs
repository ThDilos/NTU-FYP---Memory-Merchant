using System;
using System.Threading;
using UnityEngine;
using Yarn.Markup;
using Yarn.Unity;

// Retain Yarn's markup/lifecycle behaviour while reading the selected speed each
// frame. The built-in LetterTypewriter snapshots its speed when a line starts.
public sealed class AdjustableDialogueTypewriter : LetterTypewriter, IAsyncTypewriter
{
    public int LineVersion { get; private set; }
    public bool IsFullyVisible { get; private set; }

    public new void PrepareForContent(MarkupParseResult line)
    {
        LineVersion++;
        IsFullyVisible = false;
        base.PrepareForContent(line);
    }
    public new void ContentWillDismiss()
    {
        IsFullyVisible = false;
        base.ContentWillDismiss();
    }
    public new async YarnTask RunTypewriter(MarkupParseResult line, CancellationToken cancellationToken)
    {
        if (TextElement == null) return;
        TextElement.maxVisibleCharacters = 0;
        TextElement.text = line.Text;
        foreach (var handler in ActionMarkupHandlers) handler.OnLineDisplayBegin(line, TextElement);
        int count = TextElement.GetTextInfo(line.Text).characterCount;
        var sounds = new LineSounds(line);
        double budget = CharactersPerSecond > 0 ? 1d / CharactersPerSecond : 0;
        for (int i = 0; i < count; i++)
        {
            while (!cancellationToken.IsCancellationRequested && CharactersPerSecond > 0 && budget < 1d / CharactersPerSecond)
            {
                double before = Time.timeAsDouble;
                await YarnTask.Yield();
                budget += Time.timeAsDouble - before;
            }
            foreach (var handler in ActionMarkupHandlers)
                await handler.OnCharacterWillAppear(i, line, cancellationToken).SuppressCancellationThrow();
            TextElement.maxVisibleCharacters++;
            if (!cancellationToken.IsCancellationRequested && CharactersPerSecond > 0)
                sounds.Reveal(TextElement.textInfo.characterInfo[i].character);
            if (CharactersPerSecond > 0) budget -= 1d / CharactersPerSecond;
        }
        TextElement.maxVisibleCharacters = count;
        IsFullyVisible = true;
        foreach (var handler in ActionMarkupHandlers) handler.OnLineDisplayComplete();
    }

    private struct LineSounds
    {
        private static readonly float[] Inflection = { 1f, 1.055f, .97f, 1.025f, .94f, 1.04f };
        private readonly string voice;
        private char previous;
        private int syllable;
        private float nextSyllable;

        public LineSounds(MarkupParseResult line)
        {
            this = default;
            // Yarn retains its character attribute even when the name is displayed in a separate label.
            if (!line.TryGetAttributeWithName("character", out var character) ||
                !character.Properties.TryGetValue("name", out var name)) return;
            string speaker = name.StringValue;
            if (string.IsNullOrWhiteSpace(speaker)) return;
            int direction = speaker.IndexOf('(');
            if (direction >= 0)
            {
                if (speaker.IndexOf("thinking", direction, StringComparison.OrdinalIgnoreCase) >= 0) return;
                speaker = speaker.Substring(0, direction);
            }
            switch (speaker.Trim().ToLowerInvariant())
            {
                case "jade": voice = "talk_jade"; break;
                case "aunt": voice = "talk_aunt"; break;
                case "mem": voice = "talk_mem"; break;
                default: voice = "talk_neutral"; break;
            }
        }

        public void Reveal(char letter)
        {
            var audio = AudioManager.Instance;
            if (audio == null || Time.timeScale <= 0f) return;
            if (voice == null)
            {
                audio.PlayDialogueCharacter(letter);
                return;
            }

            float now = Time.time;
            bool wordStart = !char.IsLetterOrDigit(previous);
            bool vowelStart = IsVowel(letter) && !IsVowel(previous);
            previous = letter;
            if (!char.IsLetterOrDigit(letter))
            {
                if (".!?…".IndexOf(letter) >= 0) nextSyllable = Mathf.Max(nextSyllable, now + .22f);
                else if (",;:".IndexOf(letter) >= 0) nextSyllable = Mathf.Max(nextSyllable, now + .15f);
                return;
            }
            // Prefer word/vowel onsets; allow longer stretches without a vowel to carry a soft beat.
            if (now < nextSyllable || (!wordStart && !vowelStart && now < nextSyllable + .10f)) return;
            audio.PlayDialogueTone(voice, Inflection[syllable % Inflection.Length], wordStart ? .35f : .32f);
            nextSyllable = now + .11f + .012f * (syllable % 3);
            syllable++;
        }

        private static bool IsVowel(char letter) => "aeiouyAEIOUY".IndexOf(letter) >= 0;
    }
}
