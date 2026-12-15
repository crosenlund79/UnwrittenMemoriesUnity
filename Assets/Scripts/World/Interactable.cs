using UnityEngine;

namespace UnwrittenMemories
{
    public abstract class Interactable : MonoBehaviour
    {
        public string prompt = "Look";
        public virtual bool Available => enabled;
        public abstract void Use();
    }
}
