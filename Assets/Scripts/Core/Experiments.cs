namespace UnwrittenMemories
{
    /// The ten U001 horror experiments: one scene each, one Hall door each. Memory ids M001-M007 keep the numbers U000 gave them.
    public static class Experiments
    {
        public readonly struct Entry
        {
            public readonly int number; public readonly EnvironmentId id; public readonly string memory, door, title, note;
            public Entry(int n, EnvironmentId i, string m, string d, string t, string note) { number = n; id = i; memory = m; door = d; title = t; this.note = note; }
        }
        public static readonly Entry[] All =
        {
            new(1, EnvironmentId.Sink, "M002", "4718", "The Sink", "A washroom, a dirty basin, and something in the drain."),
            new(2, EnvironmentId.Carnival, "M008", "4712", "The Carnival", "Lights outside a window that should be dark."),
            new(3, EnvironmentId.BurnWard, "M004", "5224", "The Burn Ward", "Someone under the blanket. Never look."),
            new(4, EnvironmentId.Cane, "M009", "4714", "The Walking Cane", "Pick it up and they all start running."),
            new(5, EnvironmentId.MannequinMaze, "M003", "5213", "The Mannequin Maze", "A camera that sees what your eyes do not."),
            new(6, EnvironmentId.Balancing, "M001", "4716", "The Balancing Act", "A rope, a floor, and then no floor."),
            new(7, EnvironmentId.Drowning, "M005", "6012", "The Drowning", "Narrower, lower, and the water keeps rising."),
            new(8, EnvironmentId.SoundMaze, "M006", "6017", "The Sound Maze", "Find your way by ear. Beep beep."),
            new(9, EnvironmentId.SleepParalysis, "M007", "4713", "Sleep Paralysis", "You wake. You cannot move. Someone is here."),
            new(10, EnvironmentId.Forest, "M010", "4715", "The Forest", "A sunny path that does not stay sunny."),
        };
        public static Entry? Of(EnvironmentId id) { foreach (var e in All) if (e.id == id) return e; return null; }
    }
}
