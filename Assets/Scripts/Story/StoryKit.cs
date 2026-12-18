using System.Linq;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Runtime models and materials the story places into scenes it does not own (StoryBuilder.Kit makes the asset).
    public class StoryKit : ScriptableObject
    {
        public GameObject page; public Material typed, notes, signBlank; public Material[] photos;
        static StoryKit cached; public static StoryKit I => cached ? cached : cached = Resources.Load<StoryKit>("StoryKit");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { cached = null; }
        public Material Photo(string n) => photos?.FirstOrDefault(m => m && m.name == n);
    }

}
