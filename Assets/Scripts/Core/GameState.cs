using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnwrittenMemories
{
    public enum PlayMode { Menu, Story }
    [Serializable] public class JournalRecord { public string id; public float minutes; public bool resolved; public float resolvedAt; }

    /// What survives a session: how far the evening has gone, the house's clock, what has been said once, and where Claire stood.
    [Serializable]
    public class GameState
    {
        public const int Current = 3;
        public int version = Current;
        public bool started; public int stage; public float minutes = 520;                 // 08:40, the twentieth of December
        public List<string> flags = new(); public Vector3 at; public float yaw; public bool placed; public int refusals;
        /// Claire's notebook, in the order she wrote it. Older saves simply start with an empty one.
        public List<JournalRecord> journal = new(); public int chapterSeen = -1;

        public bool Has(string f) => flags.Contains(f);
        /// True the first time only.
        public bool Once(string f) { if (flags.Contains(f)) return false; flags.Add(f); return true; }

        public static string FilePath => Path.Combine(Application.persistentDataPath, "cabin.json");   // U002's state.json is left alone: it belongs to another story
        public void Save() { try { File.WriteAllText(FilePath, JsonUtility.ToJson(this, true)); } catch (Exception e) { Debug.LogWarning("State not saved: " + e.Message); } }
        public static GameState Load()
        {
            try { if (File.Exists(FilePath)) { var s = JsonUtility.FromJson<GameState>(File.ReadAllText(FilePath)); if (s != null && s.version == Current) return s; } } catch (Exception e) { Debug.LogWarning("State not read: " + e.Message); }
            return new GameState();
        }
    }
}
