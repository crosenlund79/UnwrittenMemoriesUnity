using UnityEngine;

namespace UnwrittenMemories
{
    /// Metadata for one memory. Content arrives in later milestones; doors and the floor map refer to the number.
    [CreateAssetMenu(menuName = "Unwritten Memories/Memory")]
    public class MemoryDefinition : ScriptableObject
    {
        public string id = "M000", doorNumber = "0000", title;
        [Tooltip("Addressed by the door once the memory exists. Empty = the door stays shut.")] public string sceneName;
        [TextArea] public string designNote;
    }
}
