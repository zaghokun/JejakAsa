using System.Globalization;
using UnityEngine;

namespace JejakAsa
{
    internal sealed class UI_TeksDialogBertahap
    {
        private const float SecondsPerCharacter = .024f;
        private const float SentencePause = .29f;
        private string text = "";
        private int[] starts = System.Array.Empty<int>();
        private int shown;
        private float nextAt;
        private int lettersSinceVoice;
        private Audio_JejakAsa.Suara voice;

        internal void Begin(string value, string speaker)
        {
            text = value ?? "";
            starts = StringInfo.ParseCombiningCharacters(text);
            shown = 0;
            nextAt = Time.unscaledTime;
            lettersSinceVoice = 3;
            voice = Audio_JejakAsa.VoiceFor(speaker);
        }

        internal void Tick()
        {
            float now = Time.unscaledTime;
            bool vocal = false;
            while (shown < starts.Length && now >= nextAt)
            {
                char character = text[starts[shown++]];
                int next = shown < starts.Length ? starts[shown] : text.Length;
                if (!char.IsWhiteSpace(character)) nextAt += SecondsPerCharacter;
                if (char.IsLetterOrDigit(character) && ++lettersSinceVoice >= 4)
                {
                    vocal = true;
                    lettersSinceVoice = 0;
                }
                if ((character == '.' || character == '!' || character == '?' || character == '…') &&
                    next < text.Length && char.IsWhiteSpace(text[next]))
                    nextAt += SentencePause;
            }
            if (vocal) Audio_JejakAsa.Speak(voice);
        }

        internal int VisibleLength => shown < starts.Length ? starts[shown] : text.Length;
        internal string VisibleText => text.Substring(0, VisibleLength);
        internal bool IsRevealing => VisibleLength < text.Length;

        internal bool RevealAll()
        {
            if (!IsRevealing) return false;
            shown = starts.Length;
            return true;
        }
    }
}
