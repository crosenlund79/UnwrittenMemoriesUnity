using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnwrittenMemories
{
    public enum EnvironmentId { Woodland, Hall, HospitalRoom, Sink, Carnival, BurnWard, Cane, MannequinMaze, Balancing, Drowning, SoundMaze, SleepParalysis, Forest, ShadowLab, Sunday }
    public enum PlayMode { Menu, Story, Showcase }
    public enum MemoryOutcome { Unvisited, Entered, Completed, Abandoned }

    [Serializable] public class MemoryResult { public string memoryId; public MemoryOutcome outcome; public float seconds; public string note; }

    /// What survives between environments and sessions. Central home for memory results.
    [Serializable]
    public class GameState
    {
        public int version = 1;
        public bool introSeen, hospitalEventSeen;
        public EnvironmentId environment = EnvironmentId.Woodland;
        public List<MemoryResult> memories = new();
        // U002, the story: how far Claire has understood (Story.Stage), what she has recovered, and what has already happened once
        public int stage; public List<string> found = new(), flags = new();

        public MemoryResult Memory(string id)
        {
            var r = memories.Find(m => m.memoryId == id);
            if (r == null) memories.Add(r = new MemoryResult { memoryId = id });
            return r;
        }
        public void Report(string id, MemoryOutcome o, float seconds = 0, string note = null) { var r = Memory(id); r.outcome = o; r.seconds += seconds; if (note != null) r.note = note; Save(); }

        static string FilePath => Path.Combine(Application.persistentDataPath, "state.json");
        public void Save() { try { File.WriteAllText(FilePath, JsonUtility.ToJson(this, true)); } catch (Exception e) { Debug.LogWarning("State not saved: " + e.Message); } }
        public static GameState Load()
        {
            try { if (File.Exists(FilePath)) return JsonUtility.FromJson<GameState>(File.ReadAllText(FilePath)) ?? new GameState(); } catch (Exception e) { Debug.LogWarning("State not read: " + e.Message); }
            return new GameState();
        }
    }
}
