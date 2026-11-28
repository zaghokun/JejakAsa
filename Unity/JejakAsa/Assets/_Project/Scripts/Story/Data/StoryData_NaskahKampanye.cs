using System;
using System.Collections.Generic;
using UnityEngine;

namespace JejakAsa
{
    [CreateAssetMenu(menuName = "Jejak Asa/Naskah Cerita")]
    public sealed class StoryData_NaskahKampanye : ScriptableObject
    {
        [Serializable]
        private sealed class DialogueSequence
        {
            [Tooltip("Judul urutan dialog di Inspector.")]
            public string name = "";
            [Tooltip("ID yang dipakai pemicu cerita. Pertahankan ID saat mengedit dialog.")]
            public string id = "";
            public DialogueLine[] lines = Array.Empty<DialogueLine>();
        }

        [SerializeField] private DialogueSequence[] sequences = Array.Empty<DialogueSequence>();

        private static Dictionary<string, (StoryData_NaskahKampanye asset, int position)> byId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetIndex() => byId = null;

        internal static DialogueLine[] Get(string id)
        {
            if (byId == null)
                byId = IndexSequences();

            if (!byId.TryGetValue(id, out var entry))
                throw new InvalidOperationException($"ID dialog '{id}' tidak ditemukan di Resources/NaskahCerita.");

            var sequence = entry.asset.sequences[entry.position];
            if (sequence.lines == null || sequence.lines.Length == 0)
                throw new InvalidOperationException($"Dialog '{id}' harus berisi minimal satu baris pada aset di Resources/NaskahCerita.");

            return sequence.lines;
        }

        internal static string GetText(string id) => Get(id)[0].text;

        private static Dictionary<string, (StoryData_NaskahKampanye asset, int position)> IndexSequences()
        {
            var index = new Dictionary<string, (StoryData_NaskahKampanye asset, int position)>(StringComparer.Ordinal);
            foreach (var asset in Resources.LoadAll<StoryData_NaskahKampanye>("NaskahCerita"))
            {
                for (int i = 0; i < asset.sequences.Length; i++)
                {
                    var sequence = asset.sequences[i];
                    if (sequence == null || string.IsNullOrWhiteSpace(sequence.id))
                        Debug.LogError($"Ada urutan dialog tanpa ID pada aset '{asset.name}'.", asset);
                    else if (!index.TryAdd(sequence.id, (asset, i)))
                        Debug.LogError($"ID dialog '{sequence.id}' pada aset '{asset.name}' sudah dipakai.", asset);
                }
            }
            return index;
        }
    }
}
