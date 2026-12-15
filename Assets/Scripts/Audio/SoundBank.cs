using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    public enum SoundGroup { Effects, Ambience, Music, Voice }

    [Serializable]
    public class Cue
    {
        public string name; public AudioClip[] clips = Array.Empty<AudioClip>(); public SoundGroup group;
        public float volume = 1, volumeJitter = .1f, pitch = 1, pitchJitter = .04f, min = 1, max = 25;
        public bool world = true, occlude = true, reflect; public int limit = 4;
        [NonSerialized] public int last = -1;
        public AudioClip Pick()
        {
            if (clips.Length == 0) return null; int i = UnityEngine.Random.Range(0, clips.Length); if (i == last && clips.Length > 1) i = (i + 1) % clips.Length; last = i; return clips[i];
        }
    }

    /// Every sound the game can ask for, by name. Asking for one that is missing is silence, never an error that stops play.
    public class SoundBank : ScriptableObject
    {
        public List<Cue> cues = new(); Dictionary<string, Cue> map; readonly HashSet<string> warned = new();
        public Cue Find(string n)
        {
            if (string.IsNullOrEmpty(n)) return null; if (map == null) { map = new(); foreach (var c in cues) map[c.name] = c; }
            if (map.TryGetValue(n, out var q)) return q; if (warned.Add(n)) Debug.LogWarning("No sound cue: " + n); return null;
        }
        void OnEnable() => map = null;
    }
}
